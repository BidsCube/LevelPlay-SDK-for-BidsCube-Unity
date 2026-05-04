# Bidscube LevelPlay Adapter (`com.bidscube.levelplay`)

Unity bridge plus Android and iOS LevelPlay (IronSource) **custom network adapter** sources for Bidscube. This package wires LevelPlay mediation to creatives served through **`com.bidscube.sdk`**.

## What this package is

- Unity `BidscubeLevelPlayBridge` and native glue so LevelPlay custom adapters can load and show Bidscube creatives via `UnitySendMessage`.
- Java and Objective-C adapter sources under `Runtime/Plugins` for Unity Player builds.

## What this package is not

- **Not** the Bidscube core Unity SDK (that is **`com.bidscube.sdk`** only).
- **Not** the official Unity LevelPlay / IronSource package (install separately).
- **Not** an AppLovin MAX adapter.

## Required packages

1. **`com.bidscube.sdk`** at **[v1.2.5](https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.5)** — the only core Bidscube Unity SDK; provides Android/iOS native Bidscube SDK and C# API.
2. **Official Unity LevelPlay** — **`com.unity.services.levelplay`** (version pinned per your project; example below uses **9.4.0**).
3. **This package** — **`com.bidscube.levelplay`** **[v1.0.2](https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.2)**.

## UPM example (`Packages/manifest.json`)

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/bidscube-sdk-unity.git#v1.2.5",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.2",
    "com.unity.services.levelplay": "9.4.0"
  }
}
```

For local development you can point `com.bidscube.levelplay` at a folder with `"file:../LevelPlay-SDK-for-BidsCube-Unity"`.

## Mediation model

1. Initialize **Bidscube** with `BidscubeSDK.Initialize(...)` in C# **before** relying on LevelPlay traffic (Android Java `com.bidscube.sdk.BidscubeSDK` is synced from the bridge after C# init).
2. Initialize **LevelPlay** per Unity / IronSource documentation.
3. Load and show ads **through LevelPlay** only; the custom adapter calls into the Unity bridge, which fetches creative data from the core SDK and callbacks complete the LevelPlay listener flow.

See **`Documentation~/LEVELPLAY.md`** for adapter class names, `UnitySendMessage` methods, initialization order, and troubleshooting.

## Android dependency XML (optional)

**`Editor/ISBidscubeCustomAdapterDependencies.xml`** is a placeholder for External Dependency Manager / LevelPlay-style Android Maven and iOS CocoaPods entries when a standalone native artifact is published. Until then, adapter Java/ObjC sources ship in this package and the core native stack comes from **`com.bidscube.sdk`**.

## Release and validation

- **`RELEASE.md`** — tagging and release steps.
- **`tools/verify-release-ready.sh`** — automated checks before tagging **v1.0.2**.
