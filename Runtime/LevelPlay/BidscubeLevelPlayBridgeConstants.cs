namespace BidscubeSDK
{
    /// <summary>LevelPlay ↔ Unity bridge metadata (companion package <c>com.bidscube.levelplay</c>).</summary>
    public static class BidscubeLevelPlayBridgeConstants
    {
        /// <summary>Reported to LevelPlay custom adapter dashboards where applicable.</summary>
        public const string AdapterVersion = "1.2.13";

        /// <summary>
        /// GameObject name for <c>UnitySendMessage</c> from native LevelPlay adapters.
        /// Must match <c>BIDSCUBE_LP_UNITY_BRIDGE_GAME_OBJECT</c> in iOS native glue.
        /// </summary>
        public const string UnityBridgeGameObjectName = "BidscubeLevelPlayBridge";
    }
}
