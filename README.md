# LevelPlay SDK Unity

Version: `1.0.0`

**Maintainers:** реліз через GitHub Actions і теги — див. **[RELEASE.md](RELEASE.md)** (workflow `.github/workflows/release.yml`).

Standalone Unity runtime SDK for integrating `BidscubeSDK` into Unity applications. This package also contains the Unity bridge used by LevelPlay custom adapters on Android and iOS.

## What is included

- Core Unity runtime SDK under `Runtime/BidscubeSDK`
- **Bundled native Android SDK**: `Runtime/Plugins/Android/bidscube-sdk-1.0.0.aar` (no separate Maven artifact required for Bidscube JNI / Java bridge helpers). Gradle `implementation` lines are auto-injected on export — see `Documentation~/ANDROID_BUNDLED_SDK.md`.
- LevelPlay bridge: `Runtime/BidscubeSDK/LevelPlay/BidscubeLevelPlayBridge.cs`
- iOS LevelPlay bridge and adapters under `Runtime/Plugins/iOS` (shared **`BidscubeLevelPlayAdapterShared.h`** + **`BidscubeLevelPlayISAdapterHelpers.h`**, version **1.0.0** in one place)
- Documentation for the LevelPlay mediation flow in `Documentation~/LEVELPLAY.md`

## Ad format contract

- Banner: Unity bridge exposes `GetImageAdView(...)` and returns rendered ADM back to native LevelPlay adapters.
- Interstitial: Unity bridge uses `LoadInterstitialAd(...)` and `ShowImageAd(...)`.
- Video: Unity bridge uses `LoadVideoAd(...)` and `ShowVideoAd(...)`.
- Native: Unity bridge exposes `GetNativeAdView(...)` and returns native payload JSON for host-side native ad construction.

## Installation

Add the package through Unity Package Manager:

```json
{
  "dependencies": {
    "com.bidscube.sdk": "https://github.com/BidsCube/LevelPlay-SDK-Unity.git#v1.0.0"
  }
}
```

## Quick start

```csharp
using BidscubeSDK;

BidscubeSDK.BidscubeSDK.Initialize();
BidscubeSDK.BidscubeSDK.ShowImageAd("your-placement-id");
```

## Dependencies

- `com.unity.ugui`
- `com.unity.textmeshpro`
- **Android**: Unity **Android Build Support** (for the Gradle post-processor). Target **minSdk ≥ 24** (Bidscube Android SDK). **LevelPlay / IronSource** is still required for compiling the custom adapter `.java` files (mediation SDK is not redistributed here).

## Notes

- Use `Documentation~/LEVELPLAY.md` when integrating through LevelPlay custom adapters.
- Use `README.md` and `Documentation~/INTEGRATION.md` for the Unity runtime SDK itself.
- Bidscube Android stack inside this package is self-contained; see `Documentation~/ANDROID_BUNDLED_SDK.md`.