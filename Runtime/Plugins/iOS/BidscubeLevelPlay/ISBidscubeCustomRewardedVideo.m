//
// ISBidscubeCustomRewardedVideo.m
// Rewarded: preload / show via Unity (BidscubeSDK.ShowVideoAd path in C#).
//

#import "BidscubeLevelPlayBridge.h"
#import "BidscubeLevelPlayISAdapterHelpers.h"

#if BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidscubeCustomRewardedVideo : ISBaseRewardedVideo
@end

@implementation ISBidscubeCustomRewardedVideo

- (void)loadAdWithAdData:(ISAdData *)adData delegate:(id<ISRewardedVideoAdDelegate>)delegate {
    NSString *placementId = BidscubeLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidscubeLPNotifyLoadFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISRewardedVideoAdDelegate> wDelegate = delegate;
    [BidscubeLevelPlayBridgeObjC registerVideoForPlacementId:placementId
                                                   onLoaded:^{
        BidscubeLPNotifyRewardedLoaded(wDelegate);
    }
                                                  onFailed:^(NSString *error) {
        BidscubeLPNotifyLoadFailedNoFill(wDelegate, error);
    }];
    BidscubeLevelPlayBridgeSendToUnity("LoadVideoAd", placementId.UTF8String);
}

- (BOOL)isAdAvailableWithAdData:(ISAdData *)adData {
    NSString *placementId = BidscubeLPPlacementIdFromAdData(adData);
    return placementId != nil && [BidscubeLevelPlayBridgeObjC isVideoLoadedForPlacementId:placementId];
}

- (void)showAdWithViewController:(UIViewController *)viewController
                         adData:(ISAdData *)adData
                       delegate:(id<ISRewardedVideoAdDelegate>)delegate {
    (void)viewController;
    NSString *placementId = BidscubeLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidscubeLPNotifyShowFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISRewardedVideoAdDelegate> wDelegate = delegate;
    [BidscubeLevelPlayBridgeObjC registerVideoShowForPlacementId:placementId
                                                        onOpened:^{
        BidscubeLPNotifyRewardedOpened(wDelegate);
    }
                                                        onClosed:^{
        BidscubeLPNotifyRewardedClosed(wDelegate);
    }
                                                    onShowFailed:^(NSString *error) {
        BidscubeLPNotifyShowFailed(wDelegate, error);
    }
                                                       onClicked:^{
        BidscubeLPNotifyRewardedClicked(wDelegate);
    }
                                                        onStarted:^{
        BidscubeLPNotifyRewardedStarted(wDelegate);
    }
                                                          onEnded:^{
        BidscubeLPNotifyRewardedEnded(wDelegate);
    }
                                                       onRewarded:^{
        BidscubeLPNotifyRewarded(wDelegate);
    }];
    BidscubeLevelPlayBridgeSendToUnity("ShowVideoAd", placementId.UTF8String);
}

@end

#else

@interface ISBidscubeCustomRewardedVideo : NSObject
@end
@implementation ISBidscubeCustomRewardedVideo
@end

#endif
