# LevelPlay (IronSource) — Unity path

Bidscube in LevelPlay mediation **through Unity**: the app is built in Unity, LevelPlay calls our **Android** or **iOS** adapter, and the adapter talks to **BidscubeSDK (C#)** via the runtime bridge.

## How it works

1. The Unity project includes: **LevelPlay SDK**, **Bidscube SDK** (this repo), and the **custom adapter** (Android: AAR/Java; iOS: sources under `Plugins/iOS`).
2. When building for Android/iOS, the app contains native LevelPlay adapters (Banner, Interstitial, Rewarded Video, Native).
3. LevelPlay calls our adapter (e.g. `loadAd` / `showAd`).
4. The adapter calls Unity via `UnitySendMessage("BidscubeLevelPlayBridge", "GetImageAdView", placementId)` (or another method).
5. **BidscubeLevelPlayBridge.cs** runs in Unity: it calls `BidscubeSDK` and, in callbacks, invokes native code (Java on Android, C on iOS).
6. The native adapter receives the result (View with ADM, load state, etc.) and passes it to LevelPlay via listener/delegate.

## Behavior by ad type

| Type | Call from adapter into Unity | Bridge / SDK behavior | Passed back to LevelPlay |
|------|------------------------------|------------------------|---------------------------|
| **Banner** | `GetImageAdView(placementId)` | Loads creative, returns ADM | Adapter builds View from ADM → passes View to LevelPlay; AdDisplayManager/BannerViewFactory use rendered ADM |
| **Interstitial** | `LoadInterstitialAd` then `ShowImageAd` | Load: preload; Show: `BidscubeSDK.ShowImageAd` | In-app overlay from rendered ADM |
| **Video** | `LoadVideoAd` then `ShowVideoAd` | Load: VAST fetch; Show: `BidscubeSDK.ShowVideoAd` | Render via IMAPlayerHandler and fullscreen container |
| **Native** | `GetNativeAdView(placementId)` | Returns JSON (title, body, icon, CTA, etc.) | Adapter builds native ad object for upline and passes to LevelPlay, not a View |

## What is in this repo (Unity path)

### General

- **Runtime/BidscubeSDK/LevelPlay/BidscubeLevelPlayBridge.cs**  
  C# bridge: methods invoked from native code (`GetImageAdView`, `LoadInterstitialAd`, `ShowImageAd`, `LoadVideoAd`, `ShowVideoAd`, `GetNativeAdView`) and callbacks into **Android (Java)** or **iOS (C)**. Aliases `LoadImageAd` / `LoadNativeAd` for backward compatibility.

- **Initialization**  
  Publishers must call `BidscubeSDK.Initialize()` in Unity before showing ads through LevelPlay.

### Android (Unity Player)

- **`Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/`**  
  - Bridge: `BidscubeLevelPlayBridge.java` + `BidscubeLevelPlayState.java` (shared placement state, like the native adapter).  
  - Adapters **Unity-only** (they `UnitySendMessage` to `BidscubeLevelPlayBridge`):  
    `BidscubeUnityCustomAdapter`, `BidscubeUnityCustomBanner`, `BidscubeUnityCustomInterstitial`, `BidscubeUnityCustomRewardedVideo` (**adapter version 1.0.0**).  
  - In the LevelPlay dashboard for Android Unity projects, use these classes, **not** `BidscubeCustom*` from the native AAR (those are for non-Unity apps using Java `BidscubeSDK` directly).  
  - Dependencies: **IronSource/LevelPlay** mediation (`com.ironsource.mediationsdk.*`); **bidscube-sdk** is bundled in this Unity package as **`bidscube-sdk-1.0.0.aar`** plus Maven deps injected on Gradle export (`Editor/Android/BidscubeAndroidGradlePostprocessor.cs`). You do **not** need to pull `com.bidscube:bidscube-sdk` from Maven separately. Unity `com.unity3d.player.UnityPlayer`. **minSdk ≥ 24**.  
  - Do not add a duplicate `BidscubeLevelPlayState` from another artifact (duplicate class). The native `BidscubeCustom*` package from the Android repo is only for **pure native** apps without the Unity bridge.

### iOS

- **Self-contained package:** bridge and adapters live under **`Runtime/Plugins/iOS/`** (Obj-C/C++ sources). No separate Bidscube CocoaPods artifact is required for this path. External dependency is only **LevelPlay / IronSource iOS SDK** (as for any custom network).
- **Version 1.0.0:** `kBidscubeLP_AdapterVersion` / `kBidscubeLP_NetworkSdkVersion` in **`BidscubeLevelPlayAdapterShared.h`** (aligned with Android `ADAPTER_VERSION` and Unity `Constants.SdkVersion`). Change in one place per release.
- **BidscubeLevelPlayBridge.mm** + **BidscubeLevelPlayBridge.h** — C exports for C# (`DllImport`) and `BidscubeLevelPlayBridgeObjC` (`UnitySendMessage` to `BIDSCUBE_LP_UNITY_BRIDGE_GAME_OBJECT`).
- **BidscubeLevelPlayAdapterShared.h** — version constants, `placementId` key, `BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY`, `BidscubeLPRunOnMain`.
- **BidscubeLevelPlay/BidscubeLevelPlayISAdapterHelpers.h** — shared inline helpers for IronSource (load/show errors, delegates).
- **BidscubeLevelPlay/ISBidscubeCustom*.m** — LevelPlay adapters; with IronSource in the project you get full implementation, without it stubs (`#if BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY`). Native format on iOS uses a separate LevelPlay native API, not these classes alone.

**Native iOS (Swift, no Unity)** — separate repo **`LevelPlay-SDK-iOS`**: module `LevelPlayMediationBidscubeAdapter` (CocoaPods `LevelPlayMediationBidscubeAdapter`), same `ISBidscubeCustom*` classes, adapter version **1.0.0** in `LevelPlayMediationBidscubeAdapterManifest.swift`, `networkSDKVersion` → `BidscubeSDK.Constants.sdkVersion`.

## Steps for publishers (Unity)

1. Add **LevelPlay SDK** and **Bidscube SDK** (this repo or unitypackage) to the project.
2. **Android**: Java under **`Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/`** (Unity custom adapters + `BidscubeLevelPlayBridge`) + bundled **`bidscube-sdk-1.0.0.aar`**; in the dashboard use `BidscubeUnityCustom*` classes. Add **LevelPlay (IronSource)** SDK to the project.
3. **iOS**: adapter and bridge sources are already in the repo (`Runtime/Plugins/iOS/`). Unity adds them to the Xcode project on iOS build. Link **LevelPlay (IronSource) SDK for iOS** so types like `ISBaseNetworkAdapter`, `ISBaseBanner`, etc. resolve.
4. Configure the Bidscube network in the LevelPlay dashboard (keys, placement IDs, etc.).
5. In game code, call `BidscubeSDK.Initialize()` before showing ads through LevelPlay.

After that, when building for **Android** or **iOS**, LevelPlay calls our adapter, and the adapter uses the **Unity** path (C# ↔ Java on Android, C# ↔ C/Obj-C on iOS, BidscubeSDK in C#).
