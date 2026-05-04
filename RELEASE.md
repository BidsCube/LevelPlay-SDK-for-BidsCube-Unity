# Releasing `com.bidscube.levelplay` (LevelPlay-SDK-for-BidsCube-Unity)

## Hotfix: Release v1.0.3

**Do not move or rewrite the existing `v1.0.2` tag.** Publish **`v1.0.3`** as the hotfix.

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

Current install URL:

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.3"
```

---

## Historical: v1.0.2 release process

1. **Run validation** from the repository root:

   ```bash
   ./tools/verify-release-ready.sh
   ```

2. **Manual checks**

   - `package.json`: valid JSON; `name` **com.bidscube.levelplay**; `version` **1.0.2**; `dependencies.com.bidscube.sdk` **1.2.5**; no `com.unity.services.levelplay` unless you intentionally want UPM to pull LevelPlay automatically.
   - No **`bidscube-sdk-1.0.0.aar`** (or other duplicated core Bidscube AARs) under `Runtime/Plugins/Android` — core binaries come only from **`com.bidscube.sdk`**.
   - Version **1.0.2** in:
     - `Runtime/LevelPlay/BidscubeLevelPlayBridgeConstants.cs` → `AdapterVersion`
     - `Runtime/Plugins/Android/.../BidscubeUnityCustomAdapter.java` → `ADAPTER_VERSION`, `SDK_VERSION`
     - `Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h` → `kBidscubeLP_AdapterVersion`, `kBidscubeLP_NetworkSdkVersion`
   - **`Editor/ISBidscubeCustomAdapterDependencies.xml`** present (or documented manual native integration in **`Documentation~/LEVELPLAY.md`**).

3. **Integration test** in **Unity-Test-App** (or your reference project): add packages by Git tag, resolve Android/iOS, confirm LevelPlay init and a load call through the custom adapter.

4. **Create the tag** (after committing all release files):

   ```bash
   git add .
   git commit -m "Release LevelPlay Unity adapter 1.0.2"
   git tag v1.0.2
   git push origin main
   git push origin v1.0.2
   ```

Install URL (historical):

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.2"
```

---

## Version ownership

- **`com.bidscube.sdk`** owns core SDK semver and native Bidscube stack.
- This repo tracks the **LevelPlay adapter / bridge** version (aligned with UPM `package.json` and native `ADAPTER_VERSION` / `kBidscubeLP_*`).

Keep **`com.bidscube.sdk`** on a supported release (see that package’s README). Official LevelPlay remains an **external** dependency (**`com.unity.services.levelplay`** or your vendor distribution).
