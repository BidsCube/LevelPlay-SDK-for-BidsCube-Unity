# Releasing `com.bidscube.levelplay` (LevelPlay-SDK-for-BidsCube-Unity)

After you push a **git tag** `v<semver>`, your **Release** workflow (if configured) should verify the **same adapter version** appears in:

1. `package.json` → `"version"`
2. `Runtime/LevelPlay/BidscubeLevelPlayBridgeConstants.cs` → `AdapterVersion`
3. `Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/BidscubeUnityCustomAdapter.java` → `ADAPTER_VERSION`, `SDK_VERSION`
4. `Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h` → `kBidscubeLP_AdapterVersion`, `kBidscubeLP_NetworkSdkVersion`

**Core Unity SDK versioning** is owned by **`com.bidscube.sdk`** — this companion only tracks the **LevelPlay bridge + custom adapter** slice.

## Install URL for publishers

```json
"com.bidscube.levelplay": "https://github.com/<org>/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.1"
```

Keep **`com.bidscube.sdk`** on a supported release (see that package’s README).
