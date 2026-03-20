#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;

namespace BidscubeSDK
{
    /// <summary>
    /// Mirrors native Android <see cref="com.bidscube.sdk.BidscubeSDK"/> so LevelPlay flows match the Java SDK
    /// (overlay interstitial, IMA video, Activity binding) when running on device.
    /// </summary>
    internal static class BidscubeAndroidSdkInterop
    {
        private const string SdkClass = "com.bidscube.sdk.BidscubeSDK";
        private const string BuilderClass = "com.bidscube.sdk.config.SDKConfig$Builder";
        private const string UnityPlayerClass = "com.unity3d.player.UnityPlayer";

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
                    Logger.Info($"[BidscubeAndroidSdkInterop] wait init: {e.Message}");
                }

                t += 0.1f;
                yield return new WaitForSeconds(0.1f);
            }

            Logger.Warning("[BidscubeAndroidSdkInterop] BidscubeSDK Java init wait timed out.");
        }

        /// <summary>Call after C# <see cref="BidscubeSDK.Initialize(SDKConfig)"/> so native mediation uses the same stack.</summary>
        internal static void SyncInitializeFromUnityConfig()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass(UnityPlayerClass))
                {
                    var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity == null)
                    {
                        Logger.Warning("[BidscubeAndroidSdkInterop] currentActivity is null; skipping Java SDK init.");
                        return;
                    }

                    var app = activity.Call<AndroidJavaObject>("getApplicationContext");
                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                        {
                            sdk.CallStatic("setActivity", activity);
                            return;
                        }
                    }

                    var cfg = BidscubeSDK.ActiveConfiguration;
                    if (cfg == null)
                        return;

                    using (var builder = new AndroidJavaObject(BuilderClass, app))
                    {
                        builder.Call<AndroidJavaObject>("enableLogging", cfg.EnableLogging);
                        builder.Call<AndroidJavaObject>("enableDebugMode", cfg.EnableDebugMode);
                        builder.Call<AndroidJavaObject>("defaultAdTimeout", cfg.DefaultAdTimeoutMs);
                        builder.Call<AndroidJavaObject>("defaultAdPosition", MapAdPositionToJavaEnumName(cfg.DefaultAdPosition));

                        using (var javaConfig = builder.Call<AndroidJavaObject>("build"))
                        {
                            using (var sdk = new AndroidJavaClass(SdkClass))
                            {
                                sdk.CallStatic("initialize", app, javaConfig);
                            }
                        }
                    }

                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        sdk.CallStatic("setActivity", activity);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.Warning($"[BidscubeAndroidSdkInterop] Java init failed: {e.Message}");
            }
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
                            sdk.CallStatic("setActivity", activity);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.Info($"[BidscubeAndroidSdkInterop] setActivity: {e.Message}");
            }
        }

        /// <summary>Preload interstitial creative in native Bidscube Android SDK (parity with native LevelPlay adapter).</summary>
        internal static void NativeGetImageAdView(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic<AndroidJavaObject>("getImageAdView", placementId, callback);
            }
        }

        /// <summary>Preload rewarded video in native Bidscube Android SDK (parity with native LevelPlay adapter).</summary>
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

        private static string MapAdPositionToJavaEnumName(AdPosition p)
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
