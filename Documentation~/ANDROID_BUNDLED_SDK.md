# Android: no bundled core AAR in this package

**`com.bidscube.levelplay`** does **not** ship the Bidscube Android SDK as an AAR. All core native binaries and Gradle/Maven setup come from **`com.bidscube.sdk`** (UPM **v1.2.5** or compatible).

This package only adds:

- LevelPlay custom adapter **Java** sources under `Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/`.
- Optional **`Editor/ISBidscubeCustomAdapterDependencies.xml`** for future published Maven coordinates (commented until available).

## LevelPlay / IronSource

Java sources reference `com.ironsource.mediationsdk.*`. Those classes come from the **official LevelPlay / IronSource** SDK you add to the Unity project (e.g. **`com.unity.services.levelplay`**), not from Bidscube.

## Historical note

Earlier releases documented a bundled **`bidscube-sdk-1.0.0.aar`** here; that model was removed so **`com.bidscube.sdk`** remains the single source of the core Android SDK and avoids duplicate-class errors.
