//
// BidscubeLevelPlayISAdapterHelpers.h
// IronSource-specific helpers (only compiled when <IronSource/IronSource.h> is available).
//

#ifndef BidscubeLevelPlayISAdapterHelpers_h
#define BidscubeLevelPlayISAdapterHelpers_h

#import "../BidscubeLevelPlayAdapterShared.h"

#if BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY

#import <IronSource/IronSource.h>

NS_ASSUME_NONNULL_BEGIN

static inline NSString * _Nullable BidscubeLPPlacementIdFromAdData(ISAdData *adData) {
    NSString *p = adData.configuration[kBidscubeLP_PlacementIdKey];
    return p.length ? p : nil;
}

static inline void BidscubeLPNotifyLoadFailedMissingPlacement(id delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToLoadWithErrorType:errorCode:errorMessage:)]) {
            [delegate adDidFailToLoadWithErrorType:ISAdapterErrorTypeInternal
                                         errorCode:ISAdapterErrorMissingParams
                                      errorMessage:@"Missing placementId"];
        }
    });
}

static inline void BidscubeLPNotifyLoadFailedNoFill(id delegate, NSString *_Nullable message) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToLoadWithErrorType:errorCode:errorMessage:)]) {
            [delegate adDidFailToLoadWithErrorType:ISAdapterErrorTypeNoFill
                                         errorCode:ISAdapterErrorInternal
                                      errorMessage:message ?: @""];
        }
    });
}

static inline void BidscubeLPNotifyShowFailedMissingPlacement(id delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToShowWithErrorCode:errorMessage:)]) {
            [delegate adDidFailToShowWithErrorCode:ISAdapterErrorMissingParams errorMessage:@"Missing placementId"];
        }
    });
}

static inline void BidscubeLPNotifyShowFailed(id delegate, NSString *_Nullable message) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToShowWithErrorCode:errorMessage:)]) {
            [delegate adDidFailToShowWithErrorCode:ISAdapterErrorInternal errorMessage:message ?: @"Unknown error"];
        }
    });
}

static inline void BidscubeLPNotifyInterstitialLoaded(id<ISInterstitialAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidLoad)]) {
            [delegate adDidLoad];
        }
    });
}

static inline void BidscubeLPNotifyRewardedLoaded(id<ISRewardedVideoAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidLoad)]) {
            [delegate adDidLoad];
        }
    });
}

static inline void BidscubeLPNotifyInterstitialOpened(id<ISInterstitialAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidOpen)]) {
            [delegate adDidOpen];
        }
    });
}

static inline void BidscubeLPNotifyInterstitialClosed(id<ISInterstitialAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClose)]) {
            [delegate adDidClose];
        }
    });
}

static inline void BidscubeLPNotifyInterstitialClicked(id<ISInterstitialAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClick)]) {
            [delegate adDidClick];
        }
    });
}

static inline void BidscubeLPNotifyRewardedOpened(id<ISRewardedVideoAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidOpen)]) {
            [delegate adDidOpen];
        }
    });
}

static inline void BidscubeLPNotifyRewardedClosed(id<ISRewardedVideoAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClose)]) {
            [delegate adDidClose];
        }
    });
}

static inline void BidscubeLPNotifyRewardedClicked(id<ISRewardedVideoAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClick)]) {
            [delegate adDidClick];
        }
    });
}

static inline void BidscubeLPNotifyRewardedStarted(id<ISRewardedVideoAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidStart)]) {
            [delegate adDidStart];
        }
    });
}

static inline void BidscubeLPNotifyRewardedEnded(id<ISRewardedVideoAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidEnd)]) {
            [delegate adDidEnd];
        }
    });
}

static inline void BidscubeLPNotifyRewarded(id<ISRewardedVideoAdDelegate> delegate) {
    BidscubeLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adRewarded)]) {
            [delegate adRewarded];
        }
    });
}

NS_ASSUME_NONNULL_END

#endif /* BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY */

#endif /* BidscubeLevelPlayISAdapterHelpers_h */
