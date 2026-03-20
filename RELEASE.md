# Реліз `com.bidscube.sdk` (LevelPlay-SDK-Unity)

Після push **git-тега** `v<semver>` workflow **[`.github/workflows/release.yml`](.github/workflows/release.yml)**:

1. Перевіряє, що **однакова версія** у:
   - `package.json` → `"version"`
   - `Runtime/BidscubeSDK/Core/Constants.cs` → `SdkVersion`, `LevelPlayAdapterVersion`
   - `Runtime/Plugins/Android/.../BidscubeUnityCustomAdapter.java` → `ADAPTER_VERSION`, `SDK_VERSION`
   - `Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h` → `kBidscubeLP_AdapterVersion`, `kBidscubeLP_NetworkSdkVersion`
2. Збирає **ZIP** репозиторію без `.git` і прикріплює до **GitHub Release**.

Публікації в окремий registry (як pub.dev) немає — дистрибуція через **Git + UPM**.

## Кроки для релізу (наприклад 1.0.1)

1. Онови всі згадані вище поля на нову версію (наприклад `1.0.1`). За потреби перейменуй **`bidscube-sdk-1.0.0.aar`** і онови документацію (`ANDROID_BUNDLED_SDK.md`, тощо).
2. Закоміть зміни.
3. Створи й запуш тег:

   ```bash
   git tag v1.0.1
   git push origin main
   git push origin v1.0.1
   ```

4. У **Actions** перевір успіх workflow **Release (GitHub)** і відкрий **Releases** на GitHub.

## Ручна перевірка без релізу

**Actions** → **Release (GitHub)** → **Run workflow** — виконається лише перевірка валідності `package.json` (без тега немає релізу та ZIP).

## Встановлення для паблішерів

```json
"com.bidscube.sdk": "https://github.com/<org>/LevelPlay-SDK-Unity.git#v1.0.0"
```

Заміни `<org>` і тег на свої.
