namespace BidscubeSDK
{
    /// <summary>
    /// Version metadata for <c>com.bidscube.levelplay</c>. Keep aligned with <c>package.json</c>,
    /// <see cref="BidscubeLevelPlayBridgeConstants.AdapterVersion"/>, and release tooling.
    /// Native Android core AAR filenames must match files under <c>Runtime/Plugins/Android/</c>
    /// and the four <see cref="BidscubeSDK.Android.BidscubeAndroidFeatureSet"/> modes in <c>com.bidscube.sdk</c>.
    /// </summary>
    public static class LevelPlayAdapterPackageInfo
    {
        public const string UpmVersion = "1.2.13";

        /// <summary>Native Bidscube Android SDK semver for bundled core AARs (Gradle / Maven pin).</summary>
        public const string NativeAndroidBidscubeSdkVersion = "1.2.20";

        public static string NativeAndroidBundledCoreAarLiteFileName =>
            $"bidscube-sdk-lite-no-video-{NativeAndroidBidscubeSdkVersion}.aar";

        public static string NativeAndroidBundledCoreAarWebViewVideoFileName =>
            $"bidscube-sdk-webview-video-{NativeAndroidBidscubeSdkVersion}.aar";

        public static string NativeAndroidBundledCoreAarLegacyMediaVideoFileName =>
            $"bidscube-sdk-legacy-media-video-{NativeAndroidBidscubeSdkVersion}.aar";

        public static string NativeAndroidBundledCoreAarFullFileName =>
            $"bidscube-sdk-full-video-{NativeAndroidBidscubeSdkVersion}.aar";
    }
}
