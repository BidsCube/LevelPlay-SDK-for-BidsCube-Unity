# Releasing `com.bidscube.levelplay` (LevelPlay-SDK-for-BidsCube-Unity)

## Release v1.0.6

**Peer:** install **`com.bidscube.sdk` `v1.2.16`** first (this package declares **`dependencies` → `com.bidscube.sdk`: `1.2.16`**).

1. From repo root:

   ```bash
   python3 -m json.tool package.json
   ./tools/verify-release-ready.sh
   ```

2. Commit and tag:

   ```bash
   git add -A
   git status
   git commit -m "Release com.bidscube.levelplay 1.0.6"
   git tag v1.0.6
   git push origin main
   git push origin v1.0.6
   ```

3. GitHub Actions builds the UPM ZIP on tag push; create/edit the **GitHub Release** and paste **`CHANGELOG`** section **`[1.0.6]`**.

Current install URL:

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.6"
```

---

## Historical: Release v1.0.4

**Peer:** **`com.bidscube.sdk` `v1.2.8`**.

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.4"
```

---

## Historical: Release v1.0.3

**Do not move or rewrite the existing `v1.0.2` tag.** **`v1.0.3`** was the prior hotfix.

Release **v1.0.3** steps:

1. Validate JSON:

   ```bash
   python3 -m json.tool package.json
   ```

2. Run validation script:

   ```bash
   ./tools/verify-release-ready.sh
   ```

3. Commit:

   ```bash
   git add .
   git commit -m "Hotfix LevelPlay Unity adapter 1.0.3"
   ```

4. Tag:

   ```bash
   git tag v1.0.3
   ```

5. Push:

   ```bash
   git push origin main
   git push origin v1.0.3
   ```

Historical install URL:

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.3"
```

---

## Historical: v1.0.2 release process

1. **Run validation** from the repository root:

   ```bash
   ./tools/verify-release-ready.sh
   ```

2. **Commit** changes with a clear message (version bump, changelog, docs).

3. **Tag** with `v` + semver matching `package.json` (no prerelease unless intentional).

4. **Push** branch and tag; confirm CI / GitHub Release assets if configured.

5. **`package.json`**: valid JSON; `name` **com.bidscube.levelplay**; `dependencies.com.bidscube.sdk` aligned with published core SDK.

6. **Version strings** (must match tag):

   - `Runtime/LevelPlay/BidscubeLevelPlayBridgeConstants.cs` → `AdapterVersion`
   - `Runtime/Plugins/Android/.../BidscubeUnityCustomAdapter.java` → `ADAPTER_VERSION`, `SDK_VERSION`
   - `Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h` → `kBidscubeLP_AdapterVersion`, `kBidscubeLP_NetworkSdkVersion`
