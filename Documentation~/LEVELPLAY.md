# LevelPlay (IronSource) — варіант через Unity

Інтеграція Bidscube в LevelPlay mediation **через Unity**: апка зібрана в Unity, LevelPlay викликає наш **Android-** або **iOS-**адаптер, адаптер спілкується з **BidscubeSDK (C#)** через мост у runtime.

## Як це працює

1. У Unity-проєкт додаються: **LevelPlay SDK**, **Bidscube SDK** (цей репо) і **кастомний адаптер** (Android: AAR/Java; iOS: вихідний код у `Plugins/iOS`).
2. При збірці під Android/iOS у апці є нативні адаптери LevelPlay (Banner, Interstitial, Rewarded Video, Native).
3. LevelPlay викликає наш адаптер (наприклад `loadAd` / `showAd`).
4. Адаптер викликає Unity через `UnitySendMessage("BidscubeLevelPlayBridge", "GetImageAdView", placementId)` (або інший метод).
5. У Unity виконується **BidscubeLevelPlayBridge.cs**: він викликає `BidscubeSDK` і по колбеку викликає нативний код (Java на Android, C-функції на iOS).
6. Нативний адаптер отримує результат (View з ADM, факт завантаження тощо) і передає його в LevelPlay через listener/delegate.

## Поведінка по типах реклами

| Тип        | Виклик з адаптера в Unity        | Що робить мост / SDK                         | Що передає назад в LevelPlay                          |
|-----------|-----------------------------------|----------------------------------------------|--------------------------------------------------------|
| **Banner** | `GetImageAdView(placementId)`     | Завантажує креатив, повертає ADM             | Адаптер будує View з ADM → передає View у LevelPlay; AdDisplayManager/BannerViewFactory використовують зрендерений ADM |
| **Interstitial** | `LoadInterstitialAd` → потім `ShowImageAd` | Load: прелоад; Show: `BidscubeSDK.ShowImageAd` | Overlay всередині апки на основі зрендереного ADM       |
| **Video** | `LoadVideoAd` → потім `ShowVideoAd` | Load: завантаження VAST; Show: `BidscubeSDK.ShowVideoAd` | Рендер через IMAPlayerHandler та fullscreen container   |
| **Native** | `GetNativeAdView(placementId)`    | Повертає JSON (title, body, icon, CTA тощо) | Адаптер сам формує native ad object для upline і передає його в LevelPlay, не View |

## Що є в репо (варіант через Unity)

### Загальне

- **Runtime/BidscubeSDK/LevelPlay/BidscubeLevelPlayBridge.cs**  
  Мост C#: методи для викликів з нативного коду (`GetImageAdView`, `LoadInterstitialAd`, `ShowImageAd`, `LoadVideoAd`, `ShowVideoAd`, `GetNativeAdView`) і виклики назад у **Android (Java)** або **iOS (C)**. Є аліаси `LoadImageAd`/`LoadNativeAd` для зворотної сумісності.

- **Ініціалізація**  
  Публішер у своєму Unity-коді обов’язково викликає `BidscubeSDK.Initialize()` перед показом реклами через LevelPlay.

### Android (Unity Player)

- **`Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/`**  
  - Міст: `BidscubeLevelPlayBridge.java` + `BidscubeLevelPlayState.java` (спільний стан placement-ів, як у нативному адаптері).  
  - Адаптери **тільки для збірки з Unity** (викликають `UnitySendMessage` на `BidscubeLevelPlayBridge`):  
    `BidscubeUnityCustomAdapter`, `BidscubeUnityCustomBanner`, `BidscubeUnityCustomInterstitial`, `BidscubeUnityCustomRewardedVideo` (**версія адаптера 1.0.0**).  
  - У LevelPlay dashboard для Android Unity-проєктів вказуйте ці класи, а **не** `BidscubeCustom*` з нативного AAR (ті працюють без Unity, напряму через Java `BidscubeSDK`).  
  - Залежності: **IronSource/LevelPlay** mediation (класи `com.ironsource.mediationsdk.*`), **bidscube-sdk** входить у цей Unity-пакет як **`bidscube-sdk-1.0.0.aar`** + автоматичне підключення Maven-залежностей при експорті Gradle (`Editor/Android/BidscubeAndroidGradlePostprocessor.cs`). Окремо тягнути `com.bidscube:bidscube-sdk` з Maven **не потрібно**. Unity `com.unity3d.player.UnityPlayer`. **minSdk ≥ 24**.  
  - Не додавайте одночасно дубль `BidscubeLevelPlayState` з іншого артефакту (буде duplicate class). Нативний пакет `BidscubeCustom*` з Android-репо потрібен лише для **чисто нативних** апок без Unity-моста.

### iOS

- **Автономність пакета:** міст і адаптери повністю у **`Runtime/Plugins/iOS/`** (джерельний Obj-C/++). Окремий CocoaPods-артефакт Bidscube для цього шляху **не потрібен**. Зовнішня залежність — лише **LevelPlay / IronSource iOS SDK** (як і для будь-якої custom network).
- **Версія 1.0.0:** `kBidscubeLP_AdapterVersion` / `kBidscubeLP_NetworkSdkVersion` у **`BidscubeLevelPlayAdapterShared.h`** (узгоджено з Android `ADAPTER_VERSION` і Unity `Constants.SdkVersion`). Змінюйте в одному місці при релізі.
- **BidscubeLevelPlayBridge.mm** + **BidscubeLevelPlayBridge.h** — C-експорти для C# (`DllImport`) та `BidscubeLevelPlayBridgeObjC` (`UnitySendMessage` на `BIDSCUBE_LP_UNITY_BRIDGE_GAME_OBJECT`).
- **BidscubeLevelPlayAdapterShared.h** — константи версії, ключ `placementId`, макрос `BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY`, `BidscubeLPRunOnMain`.
- **BidscubeLevelPlay/BidscubeLevelPlayISAdapterHelpers.h** — спільні inline-хелпери для IronSource (помилки завантаження/показу, делегати).
- **BidscubeLevelPlay/ISBidscubeCustom*.m** — адаптери LevelPlay; з IronSource у проєкті — повна реалізація, без нього — заглушки (`#if BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY`). Native формат на iOS — окремий LevelPlay native API, не ці класи.

**Нативний iOS (Swift, без Unity)** — окремий репозиторій **`LevelPlay-SDK-iOS`**: модуль `LevelPlayMediationBidscubeAdapter` (CocoaPods `LevelPlayMediationBidscubeAdapter`), ті самі класи `ISBidscubeCustom*`, версія адаптера **1.0.0** у `LevelPlayMediationBidscubeAdapterManifest.swift`, `networkSDKVersion` → `BidscubeSDK.Constants.sdkVersion`.

## Кроки для публішера (Unity)

1. Додати в проєкт **LevelPlay SDK** і **Bidscube SDK** (цей репо або unitypackage).
2. **Android**: Java з **`Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/`** пакета (Unity Custom адаптери + `BidscubeLevelPlayBridge`) + вбудований **`bidscube-sdk-1.0.0.aar`**; у dashboard — класи `BidscubeUnityCustom*`. Додайте **LevelPlay (IronSource)** SDK у проєкт.
3. **iOS**: вихідний код iOS-адаптерів і мосту вже в репо (`Runtime/Plugins/iOS/`). Під час збірки під iOS Unity додасть ці файли в Xcode-проєкт. Потрібно підключити **LevelPlay (IronSource) SDK для iOS**, щоб класи типу `ISBaseNetworkAdapter`, `ISBaseBanner` тощо були доступні.
4. Налаштувати мережу Bidscube в LevelPlay dashboard (ключі, placement id тощо).
5. У коді гри викликати `BidscubeSDK.Initialize()` перед показом реклами через LevelPlay.

Після цього при збірці під **Android** або **iOS** LevelPlay буде викликати наш адаптер, а адаптер — варіант **через Unity** (мост C# ↔ Java на Android, C# ↔ C/Obj-C на iOS, BidscubeSDK у C#).
