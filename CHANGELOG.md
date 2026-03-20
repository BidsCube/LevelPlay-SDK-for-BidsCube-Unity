## [1.0.0] - 2026-03-18

### Added

- Bundled **`bidscube-sdk-1.0.0.aar`** under `Runtime/Plugins/Android` and Editor **`BidscubeAndroidGradlePostprocessor`** to inject required Maven dependencies (full Bidscube Android stack without a separate Maven install). See `Documentation~/ANDROID_BUNDLED_SDK.md`.
- Unity LevelPlay bridge contract for Banner, Interstitial, Video, and Native.
- iOS bridge callback routing for interstitial and rewarded lifecycle events.
- Documentation split between core Unity SDK usage and `Documentation~/LEVELPLAY.md` for mediation flow.

### Changed

- Unified package version to `1.0.0`.
- Aligned preload/show behavior in `BidscubeLevelPlayBridge` for interstitial and video flows.
- iOS LevelPlay: refactored into **`BidscubeLevelPlayAdapterShared.h`** (version **1.0.0**, placement key, main-thread helper, IronSource macro), **`BidscubeLevelPlayISAdapterHelpers.h`**, slimmer **`BidscubeLevelPlayBridge.mm`**; adapters use shared helpers; `LEVELPLAY.md` updated.

### Notes

- The Unity package remains the runtime SDK for Unity applications.
- Native LevelPlay integration details live in `Documentation~/LEVELPLAY.md`.
