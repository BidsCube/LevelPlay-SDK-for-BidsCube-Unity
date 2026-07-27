# Bidscube LevelPlay Adapter (`com.bidscube.levelplay`)

This UPM package is **`com.bidscube.levelplay`**: a Unity ↔ native **LevelPlay (IronSource) custom adapter bridge** for Bidscube. It is **not** the Bidscube core SDK, **not** the official Unity LevelPlay package, and **not** an AppLovin adapter.

## Core SDK (required)

Add **`com.bidscube.sdk`** at **[v1.2.16](https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.16)**. Core **C# runtime**, Android export settings (**`BidscubeAndroidExportSettings`**), and shared Gradle patcher live in that package.

This adapter also ships **bundled** native **`bidscube-sdk-lite-no-video-1.2.8.aar`** (and optional **`bidscube-sdk-full-video-1.2.8.aar`**) under **`Runtime/Plugins/Android/`** for **LiteNoVideo** / **FullWithVideo** — see [`Documentation~/ANDROID_BUNDLED_SDK.md`](Documentation~/ANDROID_BUNDLED_SDK.md).

## Official LevelPlay (required, install separately)

Add **`com.unity.services.levelplay`** (or your LevelPlay distribution) from Unity / vendor docs. This adapter repo **does not** bundle the official LevelPlay SDK.

## This adapter package

Add **`com.bidscube.levelplay`** by Git tag **[v1.0.6](https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.6)**.

**Note:** Do not add a second legacy **`bidscube-sdk-1.0.0.aar`** or duplicate **`sdk-lite-no-video`** / **`sdk-full-video`** lines in Gradle — the postprocessor owns **`unityLibrary/libs/`** for the selected mode.

### Minimal `manifest.json` example

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.16",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.6"
  }
}
```

Add **`com.unity.services.levelplay`** (and any other project dependencies) alongside the entries above.

### Fuller example (core + adapter + LevelPlay)

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.16",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.6",
    "com.unity.services.levelplay": "9.4.0"
  }
}
```

For local development you can use `"com.bidscube.levelplay": "file:../LevelPlay-SDK-for-BidsCube-Unity"`.

## What this package provides

- Unity `BidscubeLevelPlayBridge` and Android/iOS adapter sources under `Runtime/Plugins`.
- Optional **`Editor/ISBidscubeCustomAdapterDependencies.xml`** for future Maven/CocoaPods lines when native artifacts are published (currently comments only).

## Mediation model

1. Initialize **`BidscubeSDK`** in C# before LevelPlay traffic (optionally pass **`.UserId(...)`** so ad requests include **`user_id`** for SSP postbacks).
2. Initialize **LevelPlay** per vendor documentation.
3. Load/show ads **through LevelPlay**; custom adapters call the bridge, which uses the core SDK for creatives.

See **`Documentation~/LEVELPLAY.md`** for class names, `UnitySendMessage`, initialization order, and troubleshooting (including invalid `package.json`).

## Release checks

- **`RELEASE.md`** — tag **v1.0.6**.
- **`tools/verify-release-ready.sh`** — run before tagging **v1.0.6**.
