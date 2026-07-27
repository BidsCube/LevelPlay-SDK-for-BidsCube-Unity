# Android: bundled Bidscube core AARs (`com.bidscube.levelplay`)

**`com.bidscube.levelplay` 1.0.6+** bundles the same **split** native artifacts as the AppLovin adapter:

| Mode | File (example) | Gradle |
|------|------------------|--------|
| **LiteNoVideo** (default) | `bidscube-sdk-lite-no-video-1.2.8.aar` | `files('libs/…')` — no Media3/IMA; postprocessor strips launcher desugaring lines |
| **FullWithVideo** | `bidscube-sdk-full-video-1.2.8.aar` or Maven | `sdk-full-video` + Media3/IMA + launcher **`desugar_jdk_libs`** |

Configure **`BidscubeAndroidExportSettings`** (from **`com.bidscube.sdk` 1.2.16**) or **Tools → Bidscube SDK → Android Build Features** in the host project. This package does **not** inject **`com.applovin:applovin-sdk`**.

Peer: install **`com.bidscube.sdk`** **1.2.16** first.

Native Android **1.2.8+** accepts publisher **`SDKConfig.Builder.userId(...)`** and sends it on ad requests as query param **`user_id`** for SSP postbacks (set from Unity via **`SDKConfig.Builder.UserId(...)`** / **`BidscubeSDK.SetUserId`**).
