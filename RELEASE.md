# Releasing `com.bidscube.sdk` (LevelPlay-SDK-Unity)

After you push a **git tag** `v<semver>`, the workflow `.github/workflows/release.yml`:

1. Verifies the **same version** appears in:
   - `package.json` → `"version"`
   - `Runtime/BidscubeSDK/Core/Constants.cs` → `SdkVersion`, `LevelPlayAdapterVersion`
   - `Runtime/Plugins/Android/.../BidscubeUnityCustomAdapter.java` → `ADAPTER_VERSION`, `SDK_VERSION`
   - `Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h` → `kBidscubeLP_AdapterVersion`, `kBidscubeLP_NetworkSdkVersion`
2. Builds a **ZIP** of the repository without `.git` and attaches it to the **GitHub Release**.

There is no separate registry (like pub.dev) — distribution is **Git + UPM**.

## Release steps (e.g. 1.0.1)

1. Bump all fields above to the new version (e.g. `1.0.1`). If needed, rename **`bidscube-sdk-1.0.0.aar`** and update docs (`ANDROID_BUNDLED_SDK.md`, etc.).
2. Commit the changes.
3. Create and push the tag:

   ```bash
   git tag v1.0.1
   git push origin main
   git push origin v1.0.1
   ```

4. In **Actions**, confirm the **Release (GitHub)** workflow succeeded and open **Releases** on GitHub.

## Manual check without a release

**Actions** → **Release (GitHub)** → **Run workflow** — only validates `package.json` (no tag means no release or ZIP).

## Install URL for publishers

```json
"com.bidscube.sdk": "https://github.com/<org>/LevelPlay-SDK-Unity.git#v1.0.0"
```

Replace `<org>` and the tag with your values.
