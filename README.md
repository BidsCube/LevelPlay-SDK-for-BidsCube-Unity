# Bidscube LevelPlay Adapter (`com.bidscube.levelplay`)

This UPM package is **`com.bidscube.levelplay`**: a Unity ↔ native **LevelPlay (IronSource) custom adapter bridge** for Bidscube. It is **not** the Bidscube core SDK, **not** the official Unity LevelPlay package, and **not** an AppLovin adapter.

**Minimum Unity:** **2022.3** (aligned with peer `com.bidscube.sdk`).

## Compatibility matrix

| Component | Version |
|-----------|---------|
| **This UPM** (`com.bidscube.levelplay`) | **1.2.13** |
| Peer **`com.bidscube.sdk`** | **1.2.18** |
| Bundled Android core AARs | **1.2.20** (lite / webview / legacy-media / full) |
| Official LevelPlay Unity | install separately (e.g. `com.unity.services.levelplay` **9.4.0+**) |
| Native LevelPlay Android adapter (Maven, non-Unity apps) | `com.bidscube:levelplay-bidscube-adapter` — **not** used by this Unity bridge |
| Native LevelPlay iOS adapter (CocoaPods) | `LevelPlayMediationBidscubeAdapter` — **not** used by this Unity bridge |

## Architecture

```text
Game (Unity)
  → BidscubeSDK.Initialize (com.bidscube.sdk)
    → LevelPlay / IronSource mediation
       → BidscubeUnityCustom* / ISBidscubeCustom* (this package)
            → BidscubeLevelPlayBridge (C#)
                 → BidscubeSDK creatives / native Java BidscubeSDK
```

Core advertising runtime (URL builders, OpenRTB response parsing, video policies, consent, `PrivacyInfo.xcprivacy` + SKAdNetwork merge) lives in **[`bidscube-sdk-unity`](https://github.com/BidsCube/bidscube-sdk-unity)** (`com.bidscube.sdk`). This repo only adds the **LevelPlay mediation layer**.

## Core SDK (required)

Add **`com.bidscube.sdk`** at **[v1.2.18](https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.18)**. Core **C# runtime**, **`BidscubeAndroidExportSettings`** (Lite / WebView / LegacyMedia / Full video), and shared **`BidscubeAndroidGradleProjectPatcher`** live there.

This adapter ships **bundled** native core AARs under **`Runtime/Plugins/Android/`** (Android PluginImporter **off**; postprocessor copies one into **`unityLibrary/libs/`**). EDM4U cannot select a single feature-set flavor at export time, so these AARs remain local until feature-set-aware Maven resolution exists. See [`Documentation~/ANDROID_BUNDLED_SDK.md`](Documentation~/ANDROID_BUNDLED_SDK.md).

| Feature set (from core) | Bundled file |
|-------------------------|--------------|
| LiteNoVideo | `bidscube-sdk-lite-no-video-1.2.20.aar` |
| WebViewVideoNoDesugar | `bidscube-sdk-webview-video-1.2.20.aar` |
| LegacyMediaVideoNoDesugar | `bidscube-sdk-legacy-media-video-1.2.20.aar` |
| FullWithVideo | `bidscube-sdk-full-video-1.2.20.aar` |

## Official LevelPlay (required, install separately)

Add **`com.unity.services.levelplay`** (or your LevelPlay distribution) from Unity / vendor docs. This adapter **does not** bundle the official LevelPlay SDK.

## This adapter package

Add **`com.bidscube.levelplay`** by Git tag **[v1.2.13](https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.2.13)**.

Do not add a second legacy **`bidscube-sdk-1.0.0.aar`** or duplicate core Maven lines — the postprocessor owns **`unityLibrary/libs/`** for the selected mode.

### Minimal `manifest.json` example

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.18",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.2.13"
  }
}
```

### Fuller example (core + adapter + LevelPlay)

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.18",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.2.13",
    "com.unity.services.levelplay": "9.4.0"
  }
}
```

## What this package provides

- Unity `BidscubeLevelPlayBridge` and Android/iOS **Unity-bridge** adapter sources under `Runtime/Plugins` (`BidscubeUnityCustom*` / `ISBidscubeCustom*`).
- Android Gradle export hook that reuses core’s **`BidscubeAndroidGradleProjectPatcher`** (no AppLovin Maven line) and injects targeted **ProGuard** keep rules for LevelPlay reflection entry points.
- iOS **`PostProcessBuild`** merges IronSource / LevelPlay **SKAdNetworkItems** without duplicates (`PrivacyInfo.xcprivacy` stays in peer `com.bidscube.sdk`).
- **Android TV / Apple TV:** Leanback manifest merge, `BidscubeTvPlatform` detection, `BidscubeTvRemoteDriver` for Unity `VideoAdView` (D-pad / Siri Remote). See [`Documentation~/TV.md`](Documentation~/TV.md).
- **`Editor/ISBidscubeCustomAdapterDependencies.xml`** — EDM4U placeholder; Unity-bridge adapters stay source-based until a Unity-flavored Maven/CocoaPods artifact is published (do not swap in native-only LevelPlay adapters).

## Mediation model

1. Call **`BidscubeSDK.Initialize(SDKConfig)`** in C# **before** LevelPlay loads the Bidscube network (optionally **`.UserId(...)`** / **`SetUserId`** for SSP `user_id`).
2. Initialize **LevelPlay** per vendor documentation.
3. Load/show ads **through LevelPlay**; custom adapters call the bridge, which uses the core SDK / native Java Bidscube for creatives.

See **`Documentation~/LEVELPLAY.md`**.

## Tests

EditMode NUnit coverage lives under **`Tests/Editor/`** (package.json / Dependencies.xml / ProGuard / AAR hygiene + TV back-policy). Open the package in a Unity **2022.3+** project with the Test Framework to run them. After first import, let Unity generate **`.meta`** for new test/editor files.

## Release checks

- **`RELEASE.md`** — tag **v1.2.13**.
- **`tools/verify-release-ready.sh`** — run before tagging.
