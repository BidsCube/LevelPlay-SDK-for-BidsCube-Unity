#if UNITY_EDITOR
using System.IO;
using UnityEditor.Android;
using UnityEngine;

namespace BidscubeSDK.Editor.Android
{
    /// <summary>
    /// Injects Maven dependencies required by the bundled <c>bidscube-sdk</c> AAR (they are not pulled transitively from a local AAR).
    /// Mirrors <c>LevelPlay-SDK-Android/sdk/build.gradle.kts</c> dependency block + core library desugaring.
    /// </summary>
    public sealed class BidscubeAndroidGradlePostprocessor : IPostGenerateGradleAndroidProject
    {
        public const string Marker = "// __BIDSCUBE_SDK_GRADLE_DEPS__";

        public int callbackOrder => 50;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            var gradlePath = FindUnityLibraryBuildGradle(path);
            if (string.IsNullOrEmpty(gradlePath))
            {
                Debug.LogWarning("[BidscubeSDK] Could not find unityLibrary/build.gradle to inject Bidscube dependencies.");
                return;
            }

            var text = File.ReadAllText(gradlePath);
            if (text.Contains(Marker))
                return;

            const string depsBlock = @"
    " + Marker + @"
    implementation 'androidx.media3:media3-common:1.4.1'
    implementation 'androidx.media3:media3-ui:1.4.1'
    implementation 'com.google.android.ump:user-messaging-platform:2.2.0'
    implementation 'com.google.android.gms:play-services-ads-identifier:18.0.1'
    implementation 'com.google.ads.interactivemedia.v3:interactivemedia:3.33.0'
    implementation 'androidx.cardview:cardview:1.0.0'
    implementation 'com.google.android.material:material:1.12.0'
    implementation 'com.github.bumptech.glide:glide:4.15.1'
    coreLibraryDesugaring 'com.android.tools:desugar_jdk_libs:2.0.4'
";

            var idx = text.IndexOf("dependencies {");
            if (idx < 0)
            {
                Debug.LogWarning("[BidscubeSDK] unityLibrary/build.gradle has no dependencies { block.");
                return;
            }

            var insertAt = idx + "dependencies {".Length;
            text = text.Insert(insertAt, depsBlock);
            text = EnsureCoreLibraryDesugaring(text);
            File.WriteAllText(gradlePath, text);
            Debug.Log("[BidscubeSDK] Injected Bidscube Android SDK Maven dependencies into " + gradlePath);
        }

        private static string EnsureCoreLibraryDesugaring(string gradle)
        {
            if (gradle.Contains("coreLibraryDesugaringEnabled"))
                return gradle;

            const string needle = "compileOptions {";
            var i = gradle.IndexOf(needle);
            if (i < 0)
                return gradle;

            var insert = i + needle.Length;
            return gradle.Insert(insert, "\n        coreLibraryDesugaringEnabled true");
        }

        private static string FindUnityLibraryBuildGradle(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;

            // Unity usually passes the Gradle root; module lives in unityLibrary/
            var nested = Path.Combine(path, "unityLibrary", "build.gradle");
            if (File.Exists(nested))
                return nested;

            var parent = Directory.GetParent(path)?.FullName;
            if (!string.IsNullOrEmpty(parent))
            {
                var up = Path.Combine(parent, "unityLibrary", "build.gradle");
                if (File.Exists(up))
                    return up;
            }

            // Older layouts: path already points at unityLibrary
            var direct = Path.Combine(path, "build.gradle");
            if (File.Exists(direct))
            {
                try
                {
                    var head = File.ReadAllText(direct);
                    if (head.Contains("com.android.library") && head.Contains("dependencies"))
                        return direct;
                }
                catch { /* ignore */ }
            }

            return null;
        }
    }
}
#endif
