# Release checklist — `com.bidscube.levelplay` v1.0.6

- [ ] `package.json` version is **`1.0.6`**
- [ ] `dependencies` → **`com.bidscube.sdk`** is **`1.2.16`**
- [ ] Bundled Android AARs are **`bidscube-sdk-*-1.2.8.aar`** (with `user_id`)
- [ ] `BidscubeLevelPlayBridgeConstants.AdapterVersion` is **`1.0.6`**
- [ ] Android `ADAPTER_VERSION` / `SDK_VERSION` are **`1.0.6`**
- [ ] iOS `kBidscubeLP_AdapterVersion` / `kBidscubeLP_NetworkSdkVersion` are **`1.0.6`**
- [ ] README / `Documentation~/LEVELPLAY.md` mention **`v1.0.6`** where applicable
- [ ] CHANGELOG has **`## [1.0.6]`**
- [ ] `RELEASE.md` mentions **`v1.0.6`**
- [ ] Run **`./tools/verify-release-ready.sh`** (exit 0)

## Tag and push

```bash
cd LevelPlay-SDK-for-BidsCube-Unity
./tools/verify-release-ready.sh
git add -A && git commit -m "Release com.bidscube.levelplay 1.0.6"
git tag v1.0.6
git push origin main && git push origin v1.0.6
```

**Order:** tag **`com.bidscube.sdk` `v1.2.16`** before this release (hard peer dependency).
