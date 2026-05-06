using BidscubeSDK;
using BidscubeSDK.Editor.Android;
using UnityEditor;
using UnityEditor.Android;

namespace BidscubeSDK.LevelPlay.Editor.Android
{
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
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarFullFileName));
        }
    }
}
