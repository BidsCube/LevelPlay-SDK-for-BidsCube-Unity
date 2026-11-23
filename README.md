# Bidscube LevelPlay Adapter (`com.bidscube.levelplay`)

This UPM package is **`com.bidscube.levelplay`**: a Unity ↔ native **LevelPlay (IronSource) custom adapter bridge** for Bidscube. It is **not** the Bidscube core SDK, **not** the official Unity LevelPlay package, and **not** an AppLovin adapter.

## Architecture

```text
Game (Unity)
  → BidscubeSDK.Initialize (com.bidscube.sdk)
  → LevelPlay / IronSource mediation
       → BidscubeUnityCustom* / ISBidscubeCustom* (this package)
            → BidscubeLevelPlayBridge (C#)
                 → BidscubeSDK creatives / native Java BidscubeSDK
```

Core advertising runtime (URL builders, OpenRTB response parsing, video policies, consent) lives in **[`bidscube-sdk-unity`](https://github.com/BidsCube/bidscube-sdk-unity)** (`com.bidscube.sdk`). This repo only adds the **LevelPlay mediation layer**.

## Core SDK (required)

Add **`com.bidscube.sdk`** at **[v1.2.18](https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.18)**. Core **C# runtime**, **`BidscubeAndroidExportSettings`** (Lite / WebView / LegacyMedia / Full video), and shared **`BidscubeAndroidGradleProjectPatcher`** live there.

This adapter ships **bundled** native core AARs under **`Runtime/Plugins/Android/`** (Android PluginImporter **off**; postprocessor copies one into **`unityLibrary/libs/`**):

| Feature set (from core) | Bundled file |
|-------------------------|--------------|
| LiteNoVideo | `bidscube-sdk-lite-no-video-1.2.20.aar` |
| WebViewVideoNoDesugar | `bidscube-sdk-webview-video-1.2.20.aar` |
| LegacyMediaVideoNoDesugar | `bidscube-sdk-legacy-media-video-1.2.20.aar` |
| FullWithVideo | `bidscube-sdk-full-video-1.2.20.aar` |

See [`Documentation~/ANDROID_BUNDLED_SDK.md`](Documentation~/ANDROID_BUNDLED_SDK.md).

## Official LevelPlay (required, install separately)

Add **`com.unity.services.levelplay`** (or your LevelPlay distribution) from Unity / vendor docs. This adapter **does not** bundle the official LevelPlay SDK.

## This adapter package

Add **`com.bidscube.levelplay`** by Git tag **[v1.0.7](https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.7)**.

Do not add a second legacy **`bidscube-sdk-1.0.0.aar`** or duplicate core Maven lines — the postprocessor owns **`unityLibrary/libs/`** for the selected mode.

### Minimal `manifest.json` example

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.18",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.7"
  }
}
```

### Fuller example (core + adapter + LevelPlay)

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.18",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.7",
    "com.unity.services.levelplay": "9.4.0"
  }
}
```

## What this package provides

- Unity `BidscubeLevelPlayBridge` and Android/iOS adapter sources under `Runtime/Plugins`.
- Android Gradle export hook that reuses core’s **`BidscubeAndroidGradleProjectPatcher`** (no AppLovin Maven line).
- **Android TV / Apple TV:** Leanback manifest merge, `BidscubeTvPlatform` detection, `BidscubeTvRemoteDriver` for Unity `VideoAdView` (D-pad / Siri Remote). See [`Documentation~/TV.md`](Documentation~/TV.md).
- Optional **`Editor/ISBidscubeCustomAdapterDependencies.xml`** for future Maven/CocoaPods lines.

## Mediation model

1. Call **`BidscubeSDK.Initialize(SDKConfig)`** in C# **before** LevelPlay loads the Bidscube network (optionally **`.UserId(...)`** / **`SetUserId`** for SSP `user_id`).
2. Initialize **LevelPlay** per vendor documentation.
3. Load/show ads **through LevelPlay**; custom adapters call the bridge, which uses the core SDK / native Java Bidscube for creatives.

See **`Documentation~/LEVELPLAY.md`**.

## Release checks

- **`RELEASE.md`** — tag **v1.0.7**.
- **`tools/verify-release-ready.sh`** — run before tagging.
