# Releasing `com.bidscube.levelplay` (LevelPlay-SDK-for-BidsCube-Unity)

## Release v1.2.13

**Peer:** install **`com.bidscube.sdk` `v1.2.18`** first (this package declares **`dependencies` → `com.bidscube.sdk`: `1.2.18`**).

**Unity:** minimum **2022.3**.

Bundled native Android core AARs: **`1.2.20`** (lite / webview / legacy-media / full-video).

1. From repo root:

   ```bash
   python3 -m json.tool package.json
   ./tools/verify-release-ready.sh
   ```

2. Commit and tag (only when explicitly instructed to publish):

   ```bash
   git add -A
   git status
   git commit -m "Release com.bidscube.levelplay 1.2.13"
   git tag v1.2.13
   git push origin main
   git push origin v1.2.13
   ```

3. GitHub Actions builds the UPM ZIP on tag push; create/edit the **GitHub Release** and paste **`CHANGELOG`** section **`[1.2.13]`**.

Current install URL:

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.2.13"
```

---

## Historical: Release v1.0.8

Local audit/prep train before aligning the UPM package to **1.2.13** (not tagged).

---

## Historical: Release v1.0.7

**Peer:** **`com.bidscube.sdk` `v1.2.18`**, native AARs **1.2.20**, Unity min was still listed as 2020.3 in older package.json.

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.7"
```

---

## Historical: Release v1.0.6

**Peer:** **`com.bidscube.sdk` `v1.2.16`**, native AARs **1.2.8** (lite + full only).

```json
"com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.6"
```
