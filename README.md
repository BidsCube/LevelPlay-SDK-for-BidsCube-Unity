# Bidscube LevelPlay Adapter (`com.bidscube.levelplay`)

This UPM package is **`com.bidscube.levelplay`**: a Unity ↔ native **LevelPlay (IronSource) custom adapter bridge** for Bidscube. It is **not** the Bidscube core SDK, **not** the official Unity LevelPlay package, and **not** an AppLovin adapter.

## Core SDK (required)

Add **`com.bidscube.sdk`** at **[v1.2.5](https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.5)**. Core Android/iOS binaries (including the Bidscube SDK AAR) come **only** from that package.

## Official LevelPlay (required, install separately)

Add **`com.unity.services.levelplay`** (or your LevelPlay distribution) from Unity / vendor docs. This adapter repo **does not** bundle the official LevelPlay SDK.

## This adapter package

Add **`com.bidscube.levelplay`** by Git tag **[v1.0.3](https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.3)**.

**Note:** `bidscube-sdk-1.0.0.aar` is **not** shipped here (and must not be duplicated); doing so causes class conflicts with **`com.bidscube.sdk`**.

### Minimal `manifest.json` example

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.5",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.3"
  }
}
```

Add **`com.unity.services.levelplay`** (and any other project dependencies) alongside the entries above.

### Fuller example (core + adapter + LevelPlay)

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.5",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.3",
    "com.unity.services.levelplay": "9.4.0"
  }
}
```

For local development you can use `"com.bidscube.levelplay": "file:../LevelPlay-SDK-for-BidsCube-Unity"`.

## What this package provides

- Unity `BidscubeLevelPlayBridge` and Android/iOS adapter sources under `Runtime/Plugins`.
- Optional **`Editor/ISBidscubeCustomAdapterDependencies.xml`** for future Maven/CocoaPods lines when native artifacts are published (currently comments only).

## Mediation model

1. Initialize **`BidscubeSDK`** in C# before LevelPlay traffic.
2. Initialize **LevelPlay** per vendor documentation.
3. Load/show ads **through LevelPlay**; custom adapters call the bridge, which uses the core SDK for creatives.

See **`Documentation~/LEVELPLAY.md`** for class names, `UnitySendMessage`, initialization order, and troubleshooting (including invalid `package.json`).

## Release checks

- **`RELEASE.md`** — tag **v1.0.3**.
- **`tools/verify-release-ready.sh`** — run before tagging **v1.0.3**.
