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
[[ "$(py_pkg "['version']")" == "1.0.7" ]] || fail "package version must be 1.0.7"
[[ "$(py_pkg "['dependencies']['com.bidscube.sdk']")" == "1.2.18" ]] || fail "com.bidscube.sdk dependency must be 1.2.18"

[[ -s Editor/ISBidscubeCustomAdapterDependencies.xml ]] || fail "Editor/ISBidscubeCustomAdapterDependencies.xml must exist and not be empty"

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

if git ls-files '*.apk' '*.aab' '*.ipa' 2>/dev/null | grep -q .; then
  fail "APK/AAB/IPA must not be tracked"
fi
for p in Library Temp Logs UserSettings; do
  if git ls-files "$p" 2>/dev/null | grep -q .; then
    fail "Unity artifact path should not be tracked: $p"
  fi
done

grep -q 'v1\.0\.7' README.md || fail "README must mention v1.0.7"
grep -q '\[1\.0\.7\]' CHANGELOG.md || fail "CHANGELOG must mention [1.0.7]"
grep -q 'v1\.0\.7' RELEASE.md || fail "RELEASE.md must mention v1.0.7"
grep -q 'UserId\|user_id' Documentation~/LEVELPLAY.md || fail "LEVELPLAY.md must document user_id"
grep -q '1\.2\.18' README.md || fail "README must mention core peer 1.2.18"

[[ -s RELEASE.md ]] || fail "RELEASE.md must not be empty"

grep -q 'public const string AdapterVersion = "1.0.7";' Runtime/LevelPlay/BidscubeLevelPlayBridgeConstants.cs || fail 'AdapterVersion must be "1.0.7"'
grep -q 'ADAPTER_VERSION = "1.0.7";' Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/BidscubeUnityCustomAdapter.java || fail 'Android ADAPTER_VERSION must be 1.0.7'
grep -q 'SDK_VERSION = "1.0.7";' Runtime/Plugins/Android/com/ironsource/adapters/custom/bidscube/BidscubeUnityCustomAdapter.java || fail 'Android SDK_VERSION must be 1.0.7'
grep -q 'kBidscubeLP_AdapterVersion = @"1.0.7";' Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h || fail 'iOS kBidscubeLP_AdapterVersion must be 1.0.7'
grep -q 'kBidscubeLP_NetworkSdkVersion = @"1.0.7";' Runtime/Plugins/iOS/BidscubeLevelPlayAdapterShared.h || fail 'iOS kBidscubeLP_NetworkSdkVersion must be 1.0.7'

grep -qi 'applovin' package.json && fail "package.json must not reference AppLovin"
grep -qi 'Adapter for AppLovin' package.json 2>/dev/null && fail 'package.json must not claim "Adapter for AppLovin SDK"'

DESC="$(py_pkg "['description']")"
echo "$DESC" | grep -qi 'applovin' && fail "package description must not reference AppLovin"

if [[ $ERR -ne 0 ]]; then
  echo "verify-release-ready: completed with errors" >&2
  exit 1
fi
echo "verify-release-ready: OK"
