package com.ironsource.adapters.custom.bidscube;

import android.app.Activity;
import android.content.Context;

import com.ironsource.mediationsdk.adunit.adapter.BaseRewardedVideo;
import com.ironsource.mediationsdk.adunit.adapter.listener.RewardedVideoAdListener;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdData;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrorType;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrors;
import com.ironsource.mediationsdk.model.NetworkSettings;
import com.unity3d.player.UnityPlayer;

import org.jetbrains.annotations.NotNull;

/**
 * Rewarded video: preload/show via Unity C# (same contract as iOS {@code ISBidscubeCustomRewardedVideo}).
 */
public class BidscubeUnityCustomRewardedVideo extends BaseRewardedVideo<BidscubeUnityCustomAdapter> {

    private static final String KEY_PLACEMENT = "placementId";
    private static final String UNITY_BRIDGE_OBJECT = "BidscubeLevelPlayBridge";

    public BidscubeUnityCustomRewardedVideo(NetworkSettings networkSettings) {
        super(networkSettings);
    }

    @Override
    public void loadAd(@NotNull AdData adData, @NotNull Context context, @NotNull RewardedVideoAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdLoadFailed(AdapterErrorType.ADAPTER_ERROR_TYPE_INTERNAL, AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }

        BidscubeLevelPlayBridge.registerRewardedLoad(placementId, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "LoadVideoAd", placementId);
    }

    @Override
    public boolean isAdAvailable(@NotNull AdData adData) {
        String placementId = adData.getString(KEY_PLACEMENT);
        return placementId != null && BidscubeLevelPlayState.loadedRewardedPlacements.contains(placementId);
    }

    @Override
    public void showAd(@NotNull AdData adData, @NotNull Activity activity, @NotNull RewardedVideoAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdShowFailed(AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }
        if (!BidscubeLevelPlayState.loadedRewardedPlacements.contains(placementId)) {
            listener.onAdShowFailed(AdapterErrors.ADAPTER_ERROR_AD_EXPIRED, "Rewarded ad is not ready");
            return;
        }

        BidscubeLevelPlayBridge.registerRewardedShow(placementId, activity, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "ShowVideoAd", placementId);
    }

    @Override
    public void destroyAd(@NotNull AdData adData) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId != null) {
            BidscubeLevelPlayState.loadedRewardedPlacements.remove(placementId);
        }
    }
}
