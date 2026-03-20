# Bundled Bidscube Android SDK (AAR)

The Unity package ships **`Runtime/Plugins/Android/bidscube-sdk-1.0.0.aar`** so you do **not** need to add `com.bidscube:bidscube-sdk` from Maven manually for:

- `BidscubeAndroidSdkInterop` (native `BidscubeSDK` from C#)
- `BidscubeLevelPlayBridge.java` (`BannerViewFactory`, etc.)

## Transitive dependencies

A local AAR does not carry Maven dependencies. On Android Gradle export, **`BidscubeAndroidGradlePostprocessor`** (Editor) injects the same `implementation` lines as the Android SDK module (`media3`, IMA, UMP, Material, Glide, desugar libs).

Requirements:

- Unity **Android Build Support** installed (Editor script uses `UnityEditor.Android`).
- Gradle project must resolve `google()` / `mavenCentral()` (Unity default).

## Rebuilding the AAR (maintainers)

From the sibling repo **`LevelPlay-SDK-Android`**:

```bash
./gradlew :sdk:assembleRelease
cp sdk/build/outputs/aar/sdk-release.aar ../LevelPlay-SDK-Unity/Runtime/Plugins/Android/bidscube-sdk-1.0.0.aar
```

Bump the filename / docs when the SDK version changes.

## LevelPlay / IronSource (not bundled)

Java adapters under `Runtime/Plugins/Android/.../BidscubeUnityCustom*.java` and **`BidscubeLevelPlayBridge.java`** reference **`com.ironsource.mediationsdk.*`**. Those classes come from the **LevelPlay (IronSource) Unity / native SDK**, not from this package. This is expected: mediation is a separate vendor SDK and is not redistributed inside Bidscube.

So:

- **Bidscube native stack**: self-contained via bundled AAR + injected Gradle deps.
- **LevelPlay custom network**: still add **IronSource LevelPlay** to the Unity project as usual.
