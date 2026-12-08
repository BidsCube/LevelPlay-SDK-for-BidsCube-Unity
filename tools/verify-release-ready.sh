#!/usr/bin/env bash
# Release sanity checks for com.bidscube.levelplay (run from repository root).
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"
ERR=0

fail() { echo "FAIL: $*" >&2; ERR=1; }

python3 -m json.tool package.json >/dev/null || fail "package.json must be valid JSON (python3 -m json.tool)"

py_pkg() { python3 -c "import json; d=json.load(open('package.json')); print(d$1)"; }

[[ "$(py_pkg "['name']")" == "com.bidscube.levelplay" ]] || fail "package name must be com.bidscube.levelplay"
[[ "$(py_pkg "['version']")" == "1.2.13" ]] || fail "package version must be 1.2.13"
[[ "$(py_pkg "['unity']")" == "2022.3" ]] || fail "package unity must be 2022.3"
[[ "$(py_pkg "['dependencies']['com.bidscube.sdk']")" == "1.2.18" ]] || fail "com.bidscube.sdk dependency must be 1.2.18"

[[ -s Editor/ISBidscubeCustomAdapterDependencies.xml ]] || fail "Editor/ISBidscubeCustomAdapterDependencies.xml must exist and not be empty"
python3 -c "import xml.etree.ElementTree as ET; ET.parse('Editor/ISBidscubeCustomAdapterDependencies.xml')" \
  || fail "Dependencies.xml must be well-formed XML"

[[ -s Runtime/Plugins/Android/proguard-user.txt ]] || fail "proguard-user.txt missing"
grep -q 'BidscubeUnityCustomAdapter' Runtime/Plugins/Android/proguard-user.txt || fail "proguard-user.txt must keep BidscubeUnityCustomAdapter"
if grep -E '^[[:space:]]*-keep[[:space:]]+class[[:space:]]+com\.bidscube\.\*\*' Runtime/Plugins/Android/proguard-user.txt >/dev/null; then
  fail "proguard-user.txt must not use broad com.bidscube.** keep"
fi

[[ -f Editor/iOS/BidscubeLevelPlayIosSkAdNetworkPostProcess.cs ]] || fail "missing iOS SKAdNetwork PostProcess"
[[ -f Tests/Editor/BidscubeLevelPlay.Editor.Tests.asmdef ]] || fail "missing Tests/Editor asmdef"
[[ -f Tests/Editor/PackageManifestAndDependenciesTests.cs ]] || fail "missing package hygiene tests"

if [[ -f Runtime/Plugins/iOS/WebView.mm ]] || [[ -f Runtime/Plugins/iOS/WebViewWithUIWebView.mm ]]; then
  fail "duplicate core WebView.mm must not ship in this adapter (use com.bidscube.sdk)"
fi

if git ls-files | grep -F 'bidscube-sdk-1.0.0.aar' >/dev/null; then
  fail "bidscube-sdk-1.0.0.aar must not be tracked"
fi
if git ls-files | grep -F 'bidscube-sdk-1.0.0.aar.meta' >/dev/null; then
  fail "bidscube-sdk-1.0.0.aar.meta must not be tracked"
fi

NATIVE_VER="$(sed -n 's/.*NativeAndroidBidscubeSdkVersion = "\([^"]*\)".*/\1/p' Runtime/LevelPlay/LevelPlayAdapterPackageInfo.cs | head -n1)"
[[ -n "$NATIVE_VER" ]] || fail "could not parse NativeAndroidBidscubeSdkVersion"
[[ "$NATIVE_VER" == "1.2.20" ]] || fail "NativeAndroidBidscubeSdkVersion must be 1.2.20"

for kind in lite-no-video webview-video legacy-media-video full-video; do
  AAR="Runtime/Plugins/Android/bidscube-sdk-${kind}-${NATIVE_VER}.aar"
  [[ -f "$AAR" ]] || fail "expected bundled core AAR at $AAR"
done

if [[ -f Runtime/Plugins/Android/bidscube-sdk-1.0.0.aar ]] || [[ -f Runtime/Plugins/Android/bidscube-sdk-1.0.0.aar.meta ]]; then
  fail "bidscube-sdk-1.0.0.aar files must not exist on disk"
fi

POST="Editor/Android/BidscubeLevelPlayAndroidGradlePostprocessor.cs"
[[ -f "$POST" ]] || fail "missing $POST"
grep -q "BidscubeAndroidGradleProjectPatcher" "$POST" || fail "$POST must delegate to BidscubeAndroidGradleProjectPatcher"
grep -q "appendAppLovinSdkDependency: false" "$POST" || fail "LevelPlay must not inject AppLovin SDK line"
grep -q "NativeAndroidBundledCoreAarWebViewVideoFileName" "$POST" || fail "$POST must pass four-flavor AAR names"
grep -q "EnsureLevelPlayAdapterProguardRules" "$POST" || fail "$POST must inject LevelPlay ProGuard rules"

if git ls-files '*.apk' '*.aab' '*.ipa' 2>/dev/null | grep -q .; then
  fail "APK/AAB/IPA must not be tracked"
fi
for p in Library Temp Logs UserSettings; do
  if git ls-files "$p" 2>/dev/null | grep -q .; then
    fail "Unity artifact path should not be tracked: $p"
  fi
done

grep -q 'v1\.2\.13' README.md || fail "README must mention v1.2.13"
grep -q '\[1\.2\.13\]' CHANGELOG.md || fail "CHANGELOG must mention [1.2.13]"
grep -q 'v1\.2\.13' RELEASE.md || fail "RELEASE.md must mention v1.2.13"
grep -q '2022\.3' README.md || fail "README must mention Unity 2022.3"
grep -q 'UserId\|user_id' Documentation~/LEVELPLAY.md || fail "LEVELPLAY.md must document user_id"
grep -q '1\.2\.18' README.md || fail "README must mention core peer 1.2.18"

[[ -s RELEASE.md ]] || fail "RELEASE.md must not be empty"

grep -q 'public const string AdapterVersion = "1.2.13";' Runtime/LevelPlay/BidscubeLevelPlayBridgeConstants.cs || fail 'AdapterVersion must be "1.2.13"'
grep -q 'public const string UpmVersion = "1.2.13";' Runtime/LevelPlay/LevelPlayAdapterPackageInfo.cs || fail 'UpmVersion must be "1.2.13"'
grep -q 'ADAPTER_VERSION = "1.2.13";' Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/BidscubeUnityCustomAdapter.java || fail 'Android ADAPTER_VERSION must be 1.2.13'
grep -q 'SDK_VERSION = "1.2.13";' Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/BidscubeUnityCustomAdapter.java || fail 'Android SDK_VERSION must be 1.2.13'
grep -q 'kBidscubeLP_AdapterVersion = @"1.2.13";' Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h || fail 'iOS kBidscubeLP_AdapterVersion must be 1.2.13'
grep -q 'kBidscubeLP_NetworkSdkVersion = @"1.2.13";' Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h || fail 'iOS kBidscubeLP_NetworkSdkVersion must be 1.2.13'

grep -qi 'applovin' package.json && fail "package.json must not reference AppLovin"
grep -qi 'Adapter for AppLovin' package.json 2>/dev/null && fail 'package.json must not claim "Adapter for AppLovin SDK"'

DESC="$(py_pkg "['description']")"
echo "$DESC" | grep -qi 'applovin' && fail "package description must not reference AppLovin"

if [[ $ERR -ne 0 ]]; then
  echo "verify-release-ready: completed with errors" >&2
  exit 1
fi
echo "verify-release-ready: OK"
