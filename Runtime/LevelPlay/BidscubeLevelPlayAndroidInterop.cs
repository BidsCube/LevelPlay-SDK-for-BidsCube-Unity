#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace BidscubeSDK
{
    /// <summary>
    /// Keeps the Java <c>com.bidscube.sdk.BidscubeSDK</c> in sync with the Unity SDK after <see cref="BidscubeSDK.Initialize(SDKConfig)"/>,
    /// so LevelPlay Android adapters that call into Java get the same config and Activity binding.
    /// </summary>
    public static class BidscubeLevelPlayAndroidInterop
    {
        private const string SdkClass = "com.bidscube.sdk.BidscubeSDK";
        private const string BuilderClass = "com.bidscube.sdk.config.SDKConfig$Builder";
        private const string UnityPlayerClass = "com.unity3d.player.UnityPlayer";

        /// <summary>
        /// Calls <c>BidscubeSDK.setActivity</c> with an explicit <see cref="AndroidJNI"/> signature of
        /// <c>(Landroid/app/Activity;)V</c> so <c>UnityPlayerGameActivity</c> is passed as a base <c>Activity</c>.
        /// Unity's high-level <c>AndroidJavaClass.CallStatic</c> can otherwise pick
        /// <c>(Lcom/unity3d/player/UnityPlayerGameActivity;)V</c>, which does not match Java overloads compiled for <c>Activity</c>.
        /// </summary>
        static void CallJavaSetActivity(AndroidJavaObject activity)
        {
            if (activity == null)
                return;

            IntPtr sdkClass = IntPtr.Zero;
            try
            {
                sdkClass = AndroidJNI.FindClass("com/bidscube/sdk/BidscubeSDK");
                if (sdkClass == IntPtr.Zero)
                {
                    Logger.Warning("[BidscubeLevelPlay] JNI: BidscubeSDK class not found.");
                    return;
                }

                var actPtr = activity.GetRawObject();
                if (actPtr == IntPtr.Zero)
                    return;

                var sigs = new[]
                {
                    "(Landroid/app/Activity;)V",
                    "(Landroid/content/Context;)V",
                    "(Lcom/unity3d/player/UnityPlayerActivity;)V",
                    "(Lcom/unity3d/player/UnityPlayerGameActivity;)V"
                };

                foreach (var sig in sigs)
                {
                    var mid = AndroidJNI.GetStaticMethodID(sdkClass, "setActivity", sig);
                    if (mid == IntPtr.Zero)
                        continue;
                    AndroidJNI.CallStaticVoidMethod(sdkClass, mid, new[] { new jvalue { l = actPtr } });
                    return;
                }

                Logger.Warning("[BidscubeLevelPlay] JNI: no matching BidscubeSDK.setActivity overload found.");
            }
            catch (Exception e)
            {
                Logger.Warning($"[BidscubeLevelPlay] JNI setActivity failed: {e.Message}");
            }
            finally
            {
                if (sdkClass != IntPtr.Zero)
                    AndroidJNI.DeleteLocalRef(sdkClass);
            }
        }

        /// <summary>Call after C# <see cref="BidscubeSDK.Initialize(SDKConfig)"/> on Android device builds.</summary>
        public static void SyncJavaBidscubeFromUnity()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass(UnityPlayerClass))
                {
                    var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity == null)
                    {
                        Logger.Warning("[BidscubeLevelPlay] currentActivity is null; skipping Java SDK init.");
                        return;
                    }

                    var app = activity.Call<AndroidJavaObject>("getApplicationContext");
                    var cfg = TryGetUnitySdkConfiguration();
                    var userId = ResolveUserId(cfg);

                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                        {
                            CallJavaSetActivity(activity);
                            // Prefer native setUserId when available (Android 1.2.8+ may only bake userId at init).
                            TryNativeSetUserId(userId);
                            return;
                        }
                    }

                    if (cfg == null)
                        return;

                    using (var builder = new AndroidJavaObject(BuilderClass, app))
                    {
                        builder.Call<AndroidJavaObject>("enableLogging", cfg.EnableLogging);
                        builder.Call<AndroidJavaObject>("enableDebugMode", cfg.EnableDebugMode);
                        builder.Call<AndroidJavaObject>("defaultAdTimeout", cfg.DefaultAdTimeoutMs);
                        builder.Call<AndroidJavaObject>("defaultAdPosition", MapAdPositionToJavaEnumName(cfg.DefaultAdPosition));
                        TryApplyOptionalBuilderMethods(builder, cfg, userId);

                        using (var javaConfig = builder.Call<AndroidJavaObject>("build"))
                        {
                            using (var sdk = new AndroidJavaClass(SdkClass))
                            {
                                sdk.CallStatic("initialize", app, javaConfig);
                            }
                        }
                    }

                    CallJavaSetActivity(activity);
                }
            }
            catch (Exception e)
            {
                Logger.Warning($"[BidscubeLevelPlay] Java init sync failed: {e.Message}");
            }
        }

        internal static IEnumerator WaitUntilJavaReady(float timeoutSeconds = 8f)
        {
            float t = 0f;
            while (t < timeoutSeconds)
            {
                try
                {
                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                            yield break;
                    }
                }
                catch (Exception e)
                {
                    Logger.Info($"[BidscubeLevelPlay] wait init: {e.Message}");
                }

                t += 0.1f;
                yield return new WaitForSeconds(0.1f);
            }

            Logger.Warning("[BidscubeLevelPlay] BidscubeSDK Java init wait timed out.");
        }

        internal static void SetActivityFromUnity()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass(UnityPlayerClass))
                {
                    var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity == null) return;
                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                            CallJavaSetActivity(activity);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.Info($"[BidscubeLevelPlay] setActivity: {e.Message}");
            }
        }

        internal static void NativeGetImageAdView(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic<AndroidJavaObject>("getImageAdView", placementId, callback);
            }
        }

        internal static void NativeGetVideoAdView(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic<AndroidJavaObject>("getVideoAdView", placementId, callback);
            }
        }

        internal static void NativeShowImageAd(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic("showImageAd", placementId, callback);
            }
        }

        internal static void NativeShowVideoAd(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic("showVideoAd", placementId, callback);
            }
        }


        static string ResolveUserId(SDKConfig cfg)
        {
            string userId = null;
            if (cfg != null)
            {
                try
                {
                    userId = cfg.UserId;
                }
                catch
                {
                    // older com.bidscube.sdk without UserId
                }
            }
            if (string.IsNullOrWhiteSpace(userId))
            {
                try
                {
                    var m = typeof(BidscubeSDK).GetMethod("GetUserId", BindingFlags.Public | BindingFlags.Static);
                    userId = m?.Invoke(null, null) as string;
                }
                catch { /* ignore */ }
            }
            return string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();
        }

        /// <summary>Parity with core <c>BidscubeAndroidSdkInterop</c>: baseURL, autoClose, userId (best-effort aliases).</summary>
        static void TryApplyOptionalBuilderMethods(AndroidJavaObject builder, SDKConfig cfg, string userId)
        {
            try
            {
                var baseUrl = cfg.BaseURL?.Trim();
                if (!string.IsNullOrEmpty(baseUrl) &&
                    !TryInvokeBuilderReturnsBuilder(builder, new[] { "baseURL", "setBaseUrl", "setBaseURL" }, baseUrl))
                {
                    Logger.Warning("[BidscubeLevelPlay] SDKConfig.Builder has no baseURL setter on this native AAR.");
                }
            }
            catch
            {
                // older SDKConfig without BaseURL
            }

            try
            {
                if (!TryInvokeBuilderReturnsBuilder(builder, new[] { "autoClose" }, cfg.AutoClose))
                {
                    Logger.Warning("[BidscubeLevelPlay] SDKConfig.Builder has no autoClose setter; upgrade native AAR for fullscreen autoClose.");
                }
            }
            catch
            {
                // older SDKConfig without AutoClose
            }

            if (string.IsNullOrWhiteSpace(userId))
                return;
            if (!TryInvokeBuilderReturnsBuilder(builder, new[] { "userId", "setUserId" }, userId.Trim()))
            {
                Logger.Warning("[BidscubeLevelPlay] native SDKConfig.Builder has no userId setter; upgrade bundled Android AAR for user_id postbacks.");
            }
        }

        static bool TryInvokeBuilderReturnsBuilder(AndroidJavaObject builder, string[] methodNames, string arg)
        {
            foreach (var name in methodNames)
            {
                try
                {
                    builder.Call(name, arg);
                    return true;
                }
                catch
                {
                    // try next
                }
            }

            return false;
        }

        static bool TryInvokeBuilderReturnsBuilder(AndroidJavaObject builder, string[] methodNames, bool arg)
        {
            foreach (var name in methodNames)
            {
                try
                {
                    builder.Call(name, arg);
                    return true;
                }
                catch
                {
                    // try next
                }
            }

            return false;
        }

        static void TryNativeSetUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return;
            try
            {
                using (var sdk = new AndroidJavaClass(SdkClass))
                {
                    if (!sdk.CallStatic<bool>("isInitialized"))
                        return;
                    sdk.CallStatic("setUserId", userId);
                }
            }
            catch (Exception e)
            {
                // Android 1.2.8 ships userId on Builder only; setUserId may be absent.
                Logger.Info($"[BidscubeLevelPlay] native setUserId skipped: {e.Message}");
            }
        }

        static SDKConfig TryGetUnitySdkConfiguration()
        {
            try
            {
                var f = typeof(BidscubeSDK).GetField("_configuration", BindingFlags.NonPublic | BindingFlags.Static);
                return f?.GetValue(null) as SDKConfig;
            }
            catch
            {
                return null;
            }
        }

        static string MapAdPositionToJavaEnumName(AdPosition p)
        {
            switch (p)
            {
                case AdPosition.AboveTheFold: return "ABOVE_THE_FOLD";
                case AdPosition.DependOnScreenSize: return "MAYBE_DEPENDING_ON_SCREEN_SIZE";
                case AdPosition.BelowTheFold: return "BELOW_THE_FOLD";
                case AdPosition.Header: return "HEADER";
                case AdPosition.Footer: return "FOOTER";
                case AdPosition.Sidebar: return "SIDEBAR";
                case AdPosition.FullScreen: return "FULL_SCREEN";
                default: return "UNKNOWN";
            }
        }
    }
}
#endif
