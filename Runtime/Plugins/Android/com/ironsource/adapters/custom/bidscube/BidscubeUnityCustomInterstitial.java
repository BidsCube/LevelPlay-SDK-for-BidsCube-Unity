package com.ironsource.adapters.custom.bidscube;

import android.app.Activity;
import android.content.Context;

import com.ironsource.mediationsdk.adunit.adapter.BaseInterstitial;
import com.ironsource.mediationsdk.adunit.adapter.listener.InterstitialAdListener;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdData;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrorType;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrors;
import com.ironsource.mediationsdk.model.NetworkSettings;
import com.unity3d.player.UnityPlayer;

import org.jetbrains.annotations.NotNull;

/**
 * Interstitial: preload and show through Unity C# (same contract as iOS {@code ISBidscubeCustomInterstitial}).
 */
public class BidscubeUnityCustomInterstitial extends BaseInterstitial<BidscubeUnityCustomAdapter> {

    private static final String KEY_PLACEMENT = "placementId";
    private static final String UNITY_BRIDGE_OBJECT = "BidscubeLevelPlayBridge";

    public BidscubeUnityCustomInterstitial(NetworkSettings networkSettings) {
        super(networkSettings);
    }

    @Override
    public void loadAd(@NotNull AdData adData, @NotNull Context context, @NotNull InterstitialAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdLoadFailed(AdapterErrorType.ADAPTER_ERROR_TYPE_INTERNAL, AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }

        BidscubeLevelPlayBridge.registerInterstitialLoad(placementId, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "LoadInterstitialAd", placementId);
    }

    @Override
    public boolean isAdAvailable(@NotNull AdData adData) {
        String placementId = adData.getString(KEY_PLACEMENT);
        return placementId != null && BidscubeLevelPlayState.loadedInterstitialPlacements.contains(placementId);
    }

    @Override
    public void showAd(@NotNull AdData adData, @NotNull Activity activity, @NotNull InterstitialAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdShowFailed(AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }
        if (!BidscubeLevelPlayState.loadedInterstitialPlacements.contains(placementId)) {
            listener.onAdShowFailed(AdapterErrors.ADAPTER_ERROR_AD_EXPIRED, "Interstitial ad is not ready");
            return;
        }

        BidscubeLevelPlayBridge.registerInterstitialShow(placementId, activity, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "ShowImageAd", placementId);
    }

    @Override
    public void destroyAd(@NotNull AdData adData) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId != null) {
            BidscubeLevelPlayState.loadedInterstitialPlacements.remove(placementId);
        }
    }
}
