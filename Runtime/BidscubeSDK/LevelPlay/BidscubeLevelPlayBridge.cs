using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace BidscubeSDK
{
    /// <summary>
    /// Bridge for LevelPlay (IronSource) custom adapters when the app is built from Unity.
    /// Android/iOS adapters call Unity via <see cref="Constants.LevelPlayUnityBridgeGameObjectName"/>; this bridge runs <see cref="BidscubeSDK.BidscubeSDK"/> and calls back to native.
    /// Versions: <see cref="Constants.SdkVersion"/> (network/SDK), <see cref="Constants.LevelPlayAdapterVersion"/> (adapter string reported natively where applicable).
    /// </summary>
    internal class BidscubeLevelPlayBridge : MonoBehaviour
    {
        private const string BridgeJavaClass = "com.ironsource.adapters.custom.bidscube.BidscubeLevelPlayBridge";
        private static readonly HashSet<string> LoadedInterstitialPlacements = new HashSet<string>();
        private static readonly HashSet<string> LoadedVideoPlacements = new HashSet<string>();
        private static readonly Dictionary<string, string> CachedInterstitialAdm = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> CachedVideoAdm = new Dictionary<string, string>();

#if UNITY_ANDROID && !UNITY_EDITOR
        private static readonly object AndroidProxyLock = new object();
        private static readonly Dictionary<string, AndroidJavaProxy> AndroidRetainedProxies = new Dictionary<string, AndroidJavaProxy>();

        private static void RetainAndroidProxy(string key, AndroidJavaProxy proxy)
        {
            lock (AndroidProxyLock)
            {
                AndroidRetainedProxies[key] = proxy;
            }
        }

        private static void ReleaseAndroidProxy(string key)
        {
            lock (AndroidProxyLock)
            {
                AndroidRetainedProxies.Remove(key);
            }
        }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
        private static void CallNative(string method, params object[] args)
        {
            try
            {
                using (var cl = new AndroidJavaClass(BridgeJavaClass))
                {
                    cl.CallStatic(method, args);
                }
            }
            catch (Exception e)
            {
                Logger.Info($"[BidscubeLevelPlayBridge] Android call failed: {method}, {e.Message}");
            }
        }
#elif UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnImageAdmLoaded(string placementId, string adm);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnImageAdLoadFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnInterstitialAdLoaded(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnInterstitialAdLoadFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnInterstitialOpened(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnInterstitialClosed(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnInterstitialShowFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnInterstitialClicked(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdmLoaded(string placementId, string adm);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdLoadFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdOpened(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdClosed(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdShowFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdClicked(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdStarted(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdEnded(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnVideoAdRewarded(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnNativeAdLoaded(string placementId, string json);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidscubeLevelPlayBridgeOnNativeAdLoadFailed(string placementId, string error);

        private static void CallNative(string method, params object[] args)
        {
            try
            {
                var pid = args != null && args.Length > 0 ? (args[0]?.ToString() ?? "") : "";
                var msg = args != null && args.Length > 1 ? (args[1]?.ToString() ?? "") : "";
                switch (method)
                {
                    case "onImageAdmLoaded": BidscubeLevelPlayBridgeOnImageAdmLoaded(pid, msg); break;
                    case "onImageAdLoadFailed": BidscubeLevelPlayBridgeOnImageAdLoadFailed(pid, msg); break;
                    case "onInterstitialAdLoaded": BidscubeLevelPlayBridgeOnInterstitialAdLoaded(pid); break;
                    case "onInterstitialAdLoadFailed": BidscubeLevelPlayBridgeOnInterstitialAdLoadFailed(pid, msg); break;
                    case "onInterstitialOpened": BidscubeLevelPlayBridgeOnInterstitialOpened(pid); break;
                    case "onInterstitialClosed": BidscubeLevelPlayBridgeOnInterstitialClosed(pid); break;
                    case "onInterstitialShowFailed": BidscubeLevelPlayBridgeOnInterstitialShowFailed(pid, msg); break;
                    case "onInterstitialClicked": BidscubeLevelPlayBridgeOnInterstitialClicked(pid); break;
                    case "onVideoAdmLoaded": BidscubeLevelPlayBridgeOnVideoAdmLoaded(pid, msg); break;
                    case "onVideoAdLoadFailed": BidscubeLevelPlayBridgeOnVideoAdLoadFailed(pid, msg); break;
                    case "onVideoAdOpened": BidscubeLevelPlayBridgeOnVideoAdOpened(pid); break;
                    case "onVideoAdClosed": BidscubeLevelPlayBridgeOnVideoAdClosed(pid); break;
                    case "onVideoAdShowFailed": BidscubeLevelPlayBridgeOnVideoAdShowFailed(pid, msg); break;
                    case "onVideoAdClicked": BidscubeLevelPlayBridgeOnVideoAdClicked(pid); break;
                    case "onVideoAdStarted": BidscubeLevelPlayBridgeOnVideoAdStarted(pid); break;
                    case "onVideoAdEnded": BidscubeLevelPlayBridgeOnVideoAdEnded(pid); break;
                    case "onVideoAdRewarded": BidscubeLevelPlayBridgeOnVideoAdRewarded(pid); break;
                    case "onNativeAdLoaded": BidscubeLevelPlayBridgeOnNativeAdLoaded(pid, msg); break;
                    case "onNativeAdLoadFailed": BidscubeLevelPlayBridgeOnNativeAdLoadFailed(pid, msg); break;
                    default: Logger.Info($"[BidscubeLevelPlayBridge] iOS unknown method: {method}"); break;
                }
            }
            catch (Exception e)
            {
                Logger.Info($"[BidscubeLevelPlayBridge] iOS call failed: {method}, {e.Message}");
            }
        }
#else
        private static void CallNative(string method, params object[] args) { }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBridgeExists()
        {
            var name = Constants.LevelPlayUnityBridgeGameObjectName;
            var existing = GameObject.Find(name);
            if (existing != null) return;
            var go = new GameObject(name);
            go.AddComponent<BidscubeLevelPlayBridge>();
            DontDestroyOnLoad(go);
            Logger.Info("[BidscubeLevelPlayBridge] Bridge GameObject created.");
        }

        // --- Called from Android/iOS via UnitySendMessage("BidscubeLevelPlayBridge", methodName, value) ---
        // Contract: Banner → GetImageAdView → callback delivers View (from rendered ADM); upline AdDisplayManager/BannerViewFactory use it.
        // Interstitial → LoadInterstitialAd (preload) then ShowImageAd → overlay in-app from rendered ADM.
        // Video → LoadVideoAd (preload) then ShowVideoAd → IMAPlayerHandler + fullscreen container.
        // Native → GetNativeAdView → callback delivers native JSON; adapter builds upline native ad object (e.g. MaxNativeAd) and passes to upline.

        /// <summary>Banner: adapter calls this to get a View; we load ADM and callback on native side with View. Upline receives View (AdDisplayManager/BannerViewFactory).</summary>
        public void GetImageAdView(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onImageAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadImageAdCoroutine(placementId));
        }

        /// <summary>Interstitial: preload; when ready native gets onInterstitialAdLoaded. Show via ShowImageAd (overlay from rendered ADM).</summary>
        public void LoadInterstitialAd(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onInterstitialAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadInterstitialAdCoroutine(placementId));
        }

        /// <summary>Interstitial: show in-app overlay from rendered ADM. Upline displays overlay internally.</summary>
        public void ShowImageAd(string placementId)
        {
            if (!BidscubeSDK.IsInitialized())
            {
                CallNative("onInterstitialShowFailed", placementId ?? "", "SDK not initialized");
                return;
            }
            if (string.IsNullOrEmpty(placementId) || !LoadedInterstitialPlacements.Contains(placementId))
            {
                CallNative("onInterstitialShowFailed", placementId ?? "", "Interstitial ad is not loaded");
                return;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            BidscubeAndroidSdkInterop.SetActivityFromUnity();
            var ishow = new InterstitialNativeShowProxy(placementId);
            RetainAndroidProxy("ishow:" + placementId, ishow);
            BidscubeAndroidSdkInterop.NativeShowImageAd(placementId, ishow);
#else
            BidscubeSDK.ShowImageAd(placementId, new LevelPlayInterstitialCallback(placementId));
#endif
        }

        /// <summary>Video: preload VAST; then ShowVideoAd renders via IMAPlayerHandler + fullscreen container.</summary>
        public void LoadVideoAd(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onVideoAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadVideoAdCoroutine(placementId));
        }

        /// <summary>Video: show fullscreen; upline uses IMAPlayerHandler and fullscreen container.</summary>
        public void ShowVideoAd(string placementId)
        {
            if (!BidscubeSDK.IsInitialized())
            {
                CallNative("onVideoAdShowFailed", placementId ?? "", "SDK not initialized");
                return;
            }
            if (string.IsNullOrEmpty(placementId) || !LoadedVideoPlacements.Contains(placementId))
            {
                CallNative("onVideoAdShowFailed", placementId ?? "", "Video ad is not loaded");
                return;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            BidscubeAndroidSdkInterop.SetActivityFromUnity();
            var vshow = new VideoNativeShowProxy(placementId);
            RetainAndroidProxy("vshow:" + placementId, vshow);
            BidscubeAndroidSdkInterop.NativeShowVideoAd(placementId, vshow);
#else
            BidscubeSDK.ShowVideoAd(placementId, new LevelPlayVideoCallback(placementId));
#endif
        }

        /// <summary>Native: adapter gets native JSON; adapter must build upline native ad object (e.g. MaxNativeAd / LevelPlay native) and pass to upline, not a View.</summary>
        public void GetNativeAdView(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onNativeAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadNativeAdCoroutine(placementId));
        }

        /// <summary>Legacy alias: use GetImageAdView.</summary>
        public void LoadImageAd(string placementId) => GetImageAdView(placementId);

        /// <summary>Legacy alias: use GetNativeAdView.</summary>
        public void LoadNativeAd(string placementId) => GetNativeAdView(placementId);

        private sealed class FetchResult
        {
            public bool Success;
            public string Text = string.Empty;
        }

        private IEnumerator FetchUrl(string url, FetchResult result)
        {
            using (var request = UnityWebRequest.Get(url))
            {
                request.SetRequestHeader("User-Agent", DeviceInfo.UserAgent);
                yield return request.SendWebRequest();
                result.Success = request.result == UnityWebRequest.Result.Success;
                result.Text = request.downloadHandler?.text?.Trim() ?? string.Empty;
                if (!result.Success && string.IsNullOrEmpty(result.Text))
                    result.Text = request.error ?? "Network error";
            }
        }

        private static string ExtractAdmFromJson(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (!text.TrimStart().StartsWith("{")) return text;
            try
            {
                var json = JsonUtility.FromJson<AdResponse>(text);
                if (json != null && !string.IsNullOrEmpty(json.GetAdmString()))
                    return json.GetAdmString();
            }
            catch { }
            return text;
        }

        private static string ExtractNativeAdmFromJson(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            var adm = ExtractAdmFromJson(text);
            return !string.IsNullOrEmpty(adm) ? adm : text;
        }

        private IEnumerator LoadImageAdCoroutine(string placementId)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidscubeAndroidSdkInterop.WaitUntilJavaReady();
            BidscubeAndroidSdkInterop.SetActivityFromUnity();
#endif
            if (!BidscubeSDK.IsInitialized())
            {
                CallNative("onImageAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
            var url = BidscubeSDK.BuildRequestURL(placementId, AdType.Image);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onImageAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onImageAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onImageAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var adm = UnwrapDocumentWrite(ExtractAdmFromJson(result.Text));
            CallNative("onImageAdmLoaded", placementId, adm ?? string.Empty);
        }

        private IEnumerator LoadInterstitialAdCoroutine(string placementId)
        {
            if (!BidscubeSDK.IsInitialized())
            {
                CallNative("onInterstitialAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidscubeAndroidSdkInterop.WaitUntilJavaReady();
            var iload = new InterstitialNativeLoadProxy(placementId);
            RetainAndroidProxy("iload:" + placementId, iload);
            BidscubeAndroidSdkInterop.NativeGetImageAdView(placementId, iload);
            yield break;
#endif
            var url = BidscubeSDK.BuildRequestURL(placementId, AdType.Image);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onInterstitialAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onInterstitialAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onInterstitialAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var adm = UnwrapDocumentWrite(ExtractAdmFromJson(result.Text));
            LoadedInterstitialPlacements.Add(placementId);
            CachedInterstitialAdm[placementId] = adm ?? string.Empty;
            CallNative("onInterstitialAdLoaded", placementId);
        }

        private IEnumerator LoadVideoAdCoroutine(string placementId)
        {
            if (!BidscubeSDK.IsInitialized())
            {
                CallNative("onVideoAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidscubeAndroidSdkInterop.WaitUntilJavaReady();
            var vload = new VideoNativeLoadProxy(placementId);
            RetainAndroidProxy("vload:" + placementId, vload);
            BidscubeAndroidSdkInterop.NativeGetVideoAdView(placementId, vload);
            yield break;
#endif
            var url = BidscubeSDK.BuildRequestURL(placementId, AdType.Video);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onVideoAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onVideoAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onVideoAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var adm = ExtractAdmFromJson(result.Text);
            LoadedVideoPlacements.Add(placementId);
            CachedVideoAdm[placementId] = adm ?? string.Empty;
            CallNative("onVideoAdmLoaded", placementId, adm ?? string.Empty);
        }

        private IEnumerator LoadNativeAdCoroutine(string placementId)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidscubeAndroidSdkInterop.WaitUntilJavaReady();
#endif
            if (!BidscubeSDK.IsInitialized())
            {
                CallNative("onNativeAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
            var url = BidscubeSDK.BuildRequestURL(placementId, AdType.Native);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onNativeAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onNativeAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onNativeAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var admJson = ExtractNativeAdmFromJson(result.Text);
            CallNative("onNativeAdLoaded", placementId, admJson ?? string.Empty);
        }

        private static string UnwrapDocumentWrite(string content)
        {
            if (string.IsNullOrEmpty(content)) return content;
            var t = content.Trim();
            if (!t.StartsWith("document.write(", StringComparison.OrdinalIgnoreCase)) return content;
            int open = t.IndexOf('(');
            if (open < 0) return content;
            var inner = t.Substring(open + 1).TrimStart();
            if (inner.EndsWith(");")) inner = inner.Substring(0, inner.Length - 2).TrimEnd();
            else if (inner.EndsWith(")")) inner = inner.Substring(0, inner.Length - 1).TrimEnd();
            if ((inner.StartsWith("\"") && inner.EndsWith("\"")) || (inner.StartsWith("'") && inner.EndsWith("'")))
                inner = inner.Substring(1, inner.Length - 2);
            return inner.Replace("\\\"", "\"").Replace("\\'", "'").Replace("\\n", "").Replace("\\r", "").Replace("\\t", "").Replace("\\/", "/");
        }

        private class LevelPlayInterstitialCallback : IAdCallback
        {
            private readonly string _placementId;

            public LevelPlayInterstitialCallback(string placementId) { _placementId = placementId; }

            public void OnAdLoading(string placementId) { }
            public void OnAdLoaded(string placementId) { }
            public void OnAdDisplayed(string placementId) => CallNative("onInterstitialOpened", _placementId);
            public void OnAdFailed(string placementId, int code, string message)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialShowFailed", _placementId, message ?? "");
            }
            public void OnAdClosed(string placementId)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialClosed", _placementId);
            }
            public void OnAdClicked(string placementId) => CallNative("onInterstitialClicked", _placementId);
            public void OnVideoAdStarted(string placementId) { }
            public void OnVideoAdCompleted(string placementId) { }
            public void OnVideoAdSkipped(string placementId) { }
            public void OnVideoAdSkippable(string placementId) { }
            public void OnInstallButtonClicked(string placementId, string buttonText) { }
        }

        private class LevelPlayVideoCallback : IAdCallback
        {
            private readonly string _placementId;

            public LevelPlayVideoCallback(string placementId) { _placementId = placementId; }

            public void OnAdLoading(string placementId) { }
            public void OnAdLoaded(string placementId) { }
            public void OnAdDisplayed(string placementId) => CallNative("onVideoAdOpened", _placementId);
            public void OnAdFailed(string placementId, int code, string message)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdShowFailed", _placementId, message ?? "");
            }
            public void OnAdClosed(string placementId)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdClosed", _placementId);
            }
            public void OnAdClicked(string placementId) => CallNative("onVideoAdClicked", _placementId);
            public void OnVideoAdStarted(string placementId) => CallNative("onVideoAdStarted", _placementId);
            public void OnVideoAdCompleted(string placementId)
            {
                CallNative("onVideoAdEnded", _placementId);
                CallNative("onVideoAdRewarded", _placementId);
            }
            public void OnVideoAdSkipped(string placementId) { }
            public void OnVideoAdSkippable(string placementId) { }
            public void OnInstallButtonClicked(string placementId, string buttonText) { }
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        /// <summary>JNI AdCallback for native interstitial preload (parity with Android LevelPlay adapter).</summary>
        private sealed class InterstitialNativeLoadProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _done;

            public InterstitialNativeLoadProxy(string placementId) : base("com.bidscube.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            public void onAdLoading(string placementId) { }

            public void onAdLoaded(string placementId)
            {
                if (_done) return;
                _done = true;
                LoadedInterstitialPlacements.Add(_placementId);
                CallNative("onInterstitialAdLoaded", _placementId);
                ReleaseAndroidProxy("iload:" + _placementId);
            }

            public void onAdDisplayed(string placementId) { }
            public void onAdClicked(string placementId) { }
            public void onAdClosed(string placementId) { }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                if (_done) return;
                _done = true;
                CallNative("onInterstitialAdLoadFailed", _placementId, errorMessage ?? "Load failed");
                ReleaseAndroidProxy("iload:" + _placementId);
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) { }
            public void onVideoAdCompleted(string placementId) { }
            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }

        private sealed class VideoNativeLoadProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _done;

            public VideoNativeLoadProxy(string placementId) : base("com.bidscube.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            public void onAdLoading(string placementId) { }

            public void onAdLoaded(string placementId)
            {
                if (_done) return;
                _done = true;
                LoadedVideoPlacements.Add(_placementId);
                CallNative("onVideoAdmLoaded", _placementId, "");
                ReleaseAndroidProxy("vload:" + _placementId);
            }

            public void onAdDisplayed(string placementId) { }
            public void onAdClicked(string placementId) { }
            public void onAdClosed(string placementId) { }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                if (_done) return;
                _done = true;
                CallNative("onVideoAdLoadFailed", _placementId, errorMessage ?? "Load failed");
                ReleaseAndroidProxy("vload:" + _placementId);
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) { }
            public void onVideoAdCompleted(string placementId) { }
            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }

        private sealed class InterstitialNativeShowProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _finished;

            public InterstitialNativeShowProxy(string placementId) : base("com.bidscube.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            private void Finish()
            {
                if (_finished) return;
                _finished = true;
                ReleaseAndroidProxy("ishow:" + _placementId);
            }

            public void onAdLoading(string placementId) { }
            public void onAdLoaded(string placementId) { }

            public void onAdDisplayed(string placementId)
            {
                CallNative("onInterstitialOpened", _placementId);
            }

            public void onAdClicked(string placementId) => CallNative("onInterstitialClicked", _placementId);

            public void onAdClosed(string placementId)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialClosed", _placementId);
                Finish();
            }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialShowFailed", _placementId, errorMessage ?? "");
                Finish();
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) { }
            public void onVideoAdCompleted(string placementId) { }
            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }

        private sealed class VideoNativeShowProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _finished;

            public VideoNativeShowProxy(string placementId) : base("com.bidscube.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            private void Finish()
            {
                if (_finished) return;
                _finished = true;
                ReleaseAndroidProxy("vshow:" + _placementId);
            }

            public void onAdLoading(string placementId) { }
            public void onAdLoaded(string placementId) { }

            public void onAdDisplayed(string placementId) => CallNative("onVideoAdOpened", _placementId);

            public void onAdClicked(string placementId) => CallNative("onVideoAdClicked", _placementId);

            public void onAdClosed(string placementId)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdClosed", _placementId);
                Finish();
            }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdShowFailed", _placementId, errorMessage ?? "");
                Finish();
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) => CallNative("onVideoAdStarted", _placementId);

            public void onVideoAdCompleted(string placementId)
            {
                CallNative("onVideoAdEnded", _placementId);
                CallNative("onVideoAdRewarded", _placementId);
            }

            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }
#endif
    }
}
