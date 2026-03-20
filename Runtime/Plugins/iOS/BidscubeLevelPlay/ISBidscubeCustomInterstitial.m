//
// ISBidscubeCustomInterstitial.m
// Interstitial: preload / show via Unity BidscubeLevelPlayBridge (C#).
//

#import "BidscubeLevelPlayBridge.h"
#import "BidscubeLevelPlayISAdapterHelpers.h"

#if BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidscubeCustomInterstitial : ISBaseInterstitial
@end

@implementation ISBidscubeCustomInterstitial

- (void)loadAdWithAdData:(ISAdData *)adData delegate:(id<ISInterstitialAdDelegate>)delegate {
    NSString *placementId = BidscubeLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidscubeLPNotifyLoadFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISInterstitialAdDelegate> wDelegate = delegate;
    [BidscubeLevelPlayBridgeObjC registerInterstitialForPlacementId:placementId
                                                          onLoaded:^{
        BidscubeLPNotifyInterstitialLoaded(wDelegate);
    }
                                                         onFailed:^(NSString *error) {
        BidscubeLPNotifyLoadFailedNoFill(wDelegate, error);
    }];
    BidscubeLevelPlayBridgeSendToUnity("LoadInterstitialAd", placementId.UTF8String);
}

- (BOOL)isAdAvailableWithAdData:(ISAdData *)adData {
    NSString *placementId = BidscubeLPPlacementIdFromAdData(adData);
    return placementId != nil && [BidscubeLevelPlayBridgeObjC isInterstitialLoadedForPlacementId:placementId];
}

- (void)showAdWithViewController:(UIViewController *)viewController
                         adData:(ISAdData *)adData
                       delegate:(id<ISInterstitialAdDelegate>)delegate {
    (void)viewController;
    NSString *placementId = BidscubeLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidscubeLPNotifyShowFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISInterstitialAdDelegate> wDelegate = delegate;
    [BidscubeLevelPlayBridgeObjC registerInterstitialShowForPlacementId:placementId
                                                               onOpened:^{
        BidscubeLPNotifyInterstitialOpened(wDelegate);
    }
                                                               onClosed:^{
        BidscubeLPNotifyInterstitialClosed(wDelegate);
    }
                                                           onShowFailed:^(NSString *error) {
        BidscubeLPNotifyShowFailed(wDelegate, error);
    }
                                                              onClicked:^{
        BidscubeLPNotifyInterstitialClicked(wDelegate);
    }];
    BidscubeLevelPlayBridgeSendToUnity("ShowImageAd", placementId.UTF8String);
}

@end

#else

@interface ISBidscubeCustomInterstitial : NSObject
@end
@implementation ISBidscubeCustomInterstitial
@end

#endif
