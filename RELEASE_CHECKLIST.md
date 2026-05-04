# Release checklist — `com.bidscube.levelplay` v1.0.3

- [ ] `package.json` is valid JSON (`python3 -m json.tool package.json`)
- [ ] `package.json` version is `1.0.3`
- [ ] Package name is `com.bidscube.levelplay`
- [ ] Dependency is `com.bidscube.sdk` **1.2.5**
- [ ] `AdapterVersion` is `1.0.3`
- [ ] README uses `v1.0.3`
- [ ] CHANGELOG has `[1.0.3]`
- [ ] `RELEASE.md` includes `v1.0.3`
- [ ] `Editor/ISBidscubeCustomAdapterDependencies.xml` is not empty
- [ ] No `bidscube-sdk-1.0.0.aar`
- [ ] No duplicated core SDK AARs under this package
- [ ] Official Unity LevelPlay SDK is not bundled (install `com.unity.services.levelplay` separately)
- [ ] No AppLovin package references
- [ ] `tools/verify-release-ready.sh` passes
- [ ] Unity-Test-App can resolve package by Git tag `v1.0.3`
