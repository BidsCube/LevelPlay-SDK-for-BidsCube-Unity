using System;
using System.IO;
using BidscubeSDK;
using BidscubeSDK.Editor.Android;
using UnityEditor.Android;

namespace BidscubeSDK.LevelPlay.Editor.Android
{
    /// <summary>
    /// LevelPlay companion: injects one Bidscube core AAR into <c>unityLibrary/libs/</c> via the shared
    /// <see cref="BidscubeAndroidGradleProjectPatcher"/> from <c>com.bidscube.sdk</c>.
    /// Does <b>not</b> inject <c>com.applovin:applovin-sdk</c> or IronSource (publisher supplies LevelPlay).
    /// </summary>
    internal sealed class BidscubeLevelPlayAndroidGradlePostprocessor : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 50;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            BidscubeAndroidGradleProjectPatcher.OnPostGenerateGradleAndroidProject(
                path,
                logPrefix: "[Bidscube LevelPlay]",
                packageAssembly: typeof(LevelPlayAdapterPackageInfo).Assembly,
                appendAppLovinSdkDependency: false,
                new BidscubeAndroidBundledCoreAarNames(
                    LevelPlayAdapterPackageInfo.NativeAndroidBidscubeSdkVersion,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarLiteFileName,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarWebViewVideoFileName,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarLegacyMediaVideoFileName,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarFullFileName));
            EnsureMaterialComponents(path);
        }

        /// <summary>
        /// Bundled core AARs may reference Material attrs (e.g. <c>?attr/colorOnSurface</c>) without a POM.
        /// </summary>
        static void EnsureMaterialComponents(string pathFromUnity)
        {
            const string coordinate = "com.google.android.material:material:1.12.0";
            var gradle = ResolveUnityLibraryGradle(pathFromUnity);
            if (string.IsNullOrEmpty(gradle) || !File.Exists(gradle))
                return;

            try
            {
                var content = File.ReadAllText(gradle);
                if (content.IndexOf("com.google.android.material:material", StringComparison.Ordinal) >= 0)
                    return;

                const string needle = "dependencies {";
                var idx = content.IndexOf(needle, StringComparison.Ordinal);
                if (idx < 0)
                {
                    UnityEngine.Debug.LogWarning(
                        "[Bidscube LevelPlay] Could not add Material Components: dependencies block not found in " + gradle);
                    return;
                }

                var insertAt = idx + needle.Length;
                content = content.Insert(insertAt, "\n    implementation '" + coordinate + "'");
                File.WriteAllText(gradle, content);
                UnityEngine.Debug.Log("[Bidscube LevelPlay] Added " + coordinate + " for BidsCube AAR resource linking.");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("[Bidscube LevelPlay] Could not add Material Components: " + e.Message);
            }
        }

        static string ResolveUnityLibraryGradle(string pathFromUnity)
        {
            if (string.IsNullOrEmpty(pathFromUnity))
                return null;

            var direct = Path.Combine(pathFromUnity, "build.gradle");
            if (File.Exists(direct) && pathFromUnity.Replace('\\', '/').EndsWith("unityLibrary", StringComparison.OrdinalIgnoreCase))
                return direct;

            var nested = Path.Combine(pathFromUnity, "unityLibrary", "build.gradle");
            if (File.Exists(nested))
                return nested;

            return File.Exists(direct) ? direct : null;
        }
    }
}
