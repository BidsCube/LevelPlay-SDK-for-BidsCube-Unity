# Android: bundled Bidscube core AARs (`com.bidscube.levelplay`)

This LevelPlay companion package ships the same **four** Bidscube Android core flavor AARs expected by **`com.bidscube.sdk`** (`BidscubeAndroidFeatureSet` + `BidscubeAndroidGradleProjectPatcher`):

| Mode | File | Notes |
|------|------|--------|
| **LiteNoVideo** | `bidscube-sdk-lite-no-video-1.2.20.aar` | No Media3/IMA; smaller graph |
| **WebViewVideoNoDesugar** | `bidscube-sdk-webview-video-1.2.20.aar` | Video without IMA desugar path |
| **LegacyMediaVideoNoDesugar** | `bidscube-sdk-legacy-media-video-1.2.20.aar` | Legacy media player path |
| **FullWithVideo** | `bidscube-sdk-full-video-1.2.20.aar` | IMA / Media3 — use for LevelPlay **rewarded/video** |

All four keep **PluginImporter → Android disabled**. On Gradle export, **`BidscubeLevelPlayAndroidGradlePostprocessor`** copies **exactly one** into **`unityLibrary/libs/`** and injects:

```gradle
implementation files('libs/bidscube-sdk-….aar')
```

Configure mode via **`BidscubeAndroidExportSettings`** (from **`com.bidscube.sdk` 1.2.18**) or **Tools → Bidscube SDK → Android Build Features**.

This package does **not** inject:

- `com.applovin:applovin-sdk`
- IronSource / LevelPlay Maven coordinates (publisher installs LevelPlay separately)

It may add **`com.google.android.material:material`** when missing so AAR resources link.

**Peer:** install **`com.bidscube.sdk` 1.2.18** first.

Publisher **`SDKConfig.UserId`** / **`BidscubeSDK.SetUserId`** is forwarded into native Java init by **`BidscubeLevelPlayAndroidInterop`** (and by core’s own Android sync on `Initialize`).
