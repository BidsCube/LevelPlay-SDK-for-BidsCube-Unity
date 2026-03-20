package com.ironsource.adapters.custom.bidscube;

import android.app.Activity;

import com.ironsource.mediationsdk.ISBannerSize;
import com.ironsource.mediationsdk.adunit.adapter.BaseBanner;
import com.ironsource.mediationsdk.adunit.adapter.listener.BannerAdListener;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdData;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrorType;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrors;
import com.ironsource.mediationsdk.model.NetworkSettings;
import com.unity3d.player.UnityPlayer;

import org.jetbrains.annotations.NotNull;

/**
 * Banner adapter that requests ADM from Unity ({@code BidscubeLevelPlayBridge}) and renders via
 * {@link com.ironsource.adapters.custom.bidscube.BidscubeLevelPlayBridge#onImageAdmLoaded}.
 */
public class BidscubeUnityCustomBanner extends BaseBanner<BidscubeUnityCustomAdapter> {

    private static final String KEY_PLACEMENT = "placementId";
    private static final String UNITY_BRIDGE_OBJECT = "BidscubeLevelPlayBridge";

    public BidscubeUnityCustomBanner(NetworkSettings networkSettings) {
        super(networkSettings);
    }

    @Override
    public void loadAd(@NotNull AdData adData, @NotNull Activity activity, @NotNull ISBannerSize bannerSize, @NotNull BannerAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdLoadFailed(AdapterErrorType.ADAPTER_ERROR_TYPE_INTERNAL, AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }

        BidscubeLevelPlayBridge.registerBannerLoad(placementId, activity, bannerSize, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "GetImageAdView", placementId);
    }

    @Override
    public void destroyAd(@NotNull AdData adData) {
    }
}
