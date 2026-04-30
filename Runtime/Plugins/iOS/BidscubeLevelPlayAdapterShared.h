//
// BidscubeLevelPlayAdapterShared.h
// Shared constants and utilities for LevelPlay (IronSource) custom adapters + Unity bridge.
// Package version 1.0.1 — keep in sync with BidscubeSDK.Constants.SdkVersion + Constants.LevelPlayAdapterVersion (C#) and Android ADAPTER_VERSION.
//
// Autonomy: this folder ships complete bridge + adapter sources; only IronSource/LevelPlay iOS SDK
// is external (same as industry standard for mediation).
//

#ifndef BidscubeLevelPlayAdapterShared_h
#define BidscubeLevelPlayAdapterShared_h

#import <Foundation/Foundation.h>
#import <dispatch/dispatch.h>

/// Reported in LevelPlay dashboard as custom adapter version (C#: Constants.LevelPlayAdapterVersion).
static NSString * const kBidscubeLP_AdapterVersion = @"1.0.1";
/// Reported as network SDK version (C#: Constants.SdkVersion).
static NSString * const kBidscubeLP_NetworkSdkVersion = @"1.0.1";

/// Instance / ad data key configured in LevelPlay dashboard.
static NSString * const kBidscubeLP_PlacementIdKey = @"placementId";

/// Unity GameObject receiving UnitySendMessage from native code.
#define BIDSCUBE_LP_UNITY_BRIDGE_GAME_OBJECT "BidscubeLevelPlayBridge"

#if defined(__has_include) && __has_include(<IronSource/IronSource.h>)
#define BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY 1
#else
#define BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY 0
#endif

/// Always hop to main queue for UI / IronSource delegate callbacks.
static inline void BidscubeLPRunOnMain(dispatch_block_t block) {
    if (!block) {
        return;
    }
    if ([NSThread isMainThread]) {
        block();
    } else {
        dispatch_async(dispatch_get_main_queue(), block);
    }
}

#endif /* BidscubeLevelPlayAdapterShared_h */
