# Bidscube LevelPlay adapter (`com.bidscube.levelplay`)

Companion UPM package (parity with **`com.bidscube.applovin.max`**): adds the **Unity ↔ LevelPlay custom adapter** bridge and Android/iOS adapter sources. **Core C# SDK and Android AARs** come from **`com.bidscube.sdk`** — do not install this package as a replacement for the core SDK.

## What you add separately

| Package | Role |
|---------|------|
| **`com.bidscube.sdk`** | Bidscube Unity runtime + native core (required). |
| **`com.unity.services.levelplay`** (or your LevelPlay distribution) | LevelPlay / IronSource mediation SDK (required). |
| **`com.bidscube.levelplay`** | This repo: `BidscubeLevelPlayBridge`, `BidscubeUnityCustom*`, iOS glue. |

## UPM (`manifest.json`)

```json
{
  "dependencies": {
    "com.bidscube.sdk": "1.2.5",
    "com.bidscube.levelplay": "https://github.com/BidsCube/LevelPlay-SDK-for-BidsCube-Unity.git#v1.0.1",
    "com.unity.services.levelplay": "9.4.0"
  }
}
```

For local development you can use `"com.bidscube.levelplay": "file:../LevelPlay-SDK-for-BidsCube-Unity"` instead. Release **1.0.1**: Git tag **`v1.0.1`** must match `package.json` (see `RELEASE.md`, `CHANGELOG.md`).

## Mediation-only mental model

Same as AppLovin MAX: **load and show ads only through LevelPlay** after dashboard setup. The Unity bridge exists so native **BidscubeUnityCustom*** adapters can call `UnitySendMessage` into `BidscubeLevelPlayBridge` and reuse **Bidscube** creatives.

See **`Documentation~/LEVELPLAY.md`** for adapter class names and initialization order (**Bidscube** init before traffic).
