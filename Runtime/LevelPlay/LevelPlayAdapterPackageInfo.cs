namespace BidscubeSDK
{
    /// <summary>Bundled native Bidscube Android core AAR names for <c>com.bidscube.levelplay</c> Gradle export.</summary>
    public static class LevelPlayAdapterPackageInfo
    {
        public const string NativeAndroidBidscubeSdkVersion = "1.2.8";

        public static string NativeAndroidBundledCoreAarLiteFileName =>
            $"bidscube-sdk-lite-no-video-{NativeAndroidBidscubeSdkVersion}.aar";

        public static string NativeAndroidBundledCoreAarFullFileName =>
            $"bidscube-sdk-full-video-{NativeAndroidBidscubeSdkVersion}.aar";
    }
}
