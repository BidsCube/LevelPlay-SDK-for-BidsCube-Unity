//
// BidscubeLevelPlayBridge.mm
// Unity (C#) ↔ native LevelPlay adapters. C exports match BidscubeLevelPlayBridge.cs DllImports.
// Versions: see BidscubeLevelPlayAdapterShared.h (1.0.2).
//

#import <Foundation/Foundation.h>
#import "BidscubeLevelPlayAdapterShared.h"
#import "BidscubeLevelPlayBridge.h"

extern "C" void UnitySendMessage(const char *obj, const char *method, const char *msg);

static dispatch_queue_t mainQueue(void) {
    return dispatch_get_main_queue();
}

typedef void (^BidscubeBridgeBannerLoaded)(NSString *adm);
typedef void (^BidscubeBridgeBannerFailed)(NSString *error);
typedef void (^BidscubeBridgeInterstitialLoaded)(void);
typedef void (^BidscubeBridgeInterstitialFailed)(NSString *error);
typedef void (^BidscubeBridgeVideoLoaded)(void);
typedef void (^BidscubeBridgeVideoFailed)(NSString *error);
typedef void (^BidscubeBridgeNativeLoaded)(NSString *json);
typedef void (^BidscubeBridgeNativeFailed)(NSString *error);

@interface BidscubeBridgeInterstitialCallbacks : NSObject
@property (nonatomic, copy) BidscubeBridgeInterstitialLoaded onLoaded;
@property (nonatomic, copy) BidscubeBridgeInterstitialFailed onFailed;
@property (nonatomic, copy) dispatch_block_t onOpened;
@property (nonatomic, copy) dispatch_block_t onClosed;
@property (nonatomic, copy) BidscubeBridgeInterstitialFailed onShowFailed;
@property (nonatomic, copy) dispatch_block_t onClicked;
@end
@implementation BidscubeBridgeInterstitialCallbacks
@end

@interface BidscubeBridgeVideoCallbacks : NSObject
@property (nonatomic, copy) BidscubeBridgeVideoLoaded onLoaded;
@property (nonatomic, copy) BidscubeBridgeVideoFailed onFailed;
@property (nonatomic, copy) dispatch_block_t onOpened;
@property (nonatomic, copy) dispatch_block_t onClosed;
@property (nonatomic, copy) BidscubeBridgeVideoFailed onShowFailed;
@property (nonatomic, copy) dispatch_block_t onClicked;
@property (nonatomic, copy) dispatch_block_t onStarted;
@property (nonatomic, copy) dispatch_block_t onEnded;
@property (nonatomic, copy) dispatch_block_t onRewarded;
@end
@implementation BidscubeBridgeVideoCallbacks
@end

static NSMutableDictionary<NSString *, NSArray *> *s_bannerCallbacks;
static NSMutableDictionary<NSString *, BidscubeBridgeInterstitialCallbacks *> *s_interstitialCallbacks;
static NSMutableDictionary<NSString *, BidscubeBridgeVideoCallbacks *> *s_videoCallbacks;
static NSMutableDictionary<NSString *, NSArray *> *s_nativeCallbacks;
static NSMutableSet<NSString *> *s_loadedInterstitialPlacements;
static NSMutableSet<NSString *> *s_loadedVideoPlacements;

static void ensureMaps(void) {
    if (!s_bannerCallbacks) s_bannerCallbacks = [NSMutableDictionary dictionary];
    if (!s_interstitialCallbacks) s_interstitialCallbacks = [NSMutableDictionary dictionary];
    if (!s_videoCallbacks) s_videoCallbacks = [NSMutableDictionary dictionary];
    if (!s_nativeCallbacks) s_nativeCallbacks = [NSMutableDictionary dictionary];
    if (!s_loadedInterstitialPlacements) s_loadedInterstitialPlacements = [NSMutableSet set];
    if (!s_loadedVideoPlacements) s_loadedVideoPlacements = [NSMutableSet set];
}

@implementation BidscubeLevelPlayBridgeObjC

+ (void)sendToUnity:(NSString *)method value:(NSString *)value {
    const char *obj = BIDSCUBE_LP_UNITY_BRIDGE_GAME_OBJECT;
    const char *m = method.UTF8String ?: "";
    const char *v = (value && value.length) ? value.UTF8String : "";
    UnitySendMessage(obj, m, v);
}

+ (void)registerBannerForPlacementId:(NSString *)placementId onLoaded:(BidscubeBridgeBannerLoaded)onLoaded onFailed:(BidscubeBridgeBannerFailed)onFailed {
    ensureMaps();
    if (placementId && onLoaded && onFailed)
        s_bannerCallbacks[placementId] = @[ onLoaded, onFailed ];
}

+ (void)registerInterstitialForPlacementId:(NSString *)placementId onLoaded:(BidscubeBridgeInterstitialLoaded)onLoaded onFailed:(BidscubeBridgeInterstitialFailed)onFailed {
    ensureMaps();
    if (!placementId.length) return;
    BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[placementId] ?: [BidscubeBridgeInterstitialCallbacks new];
    callbacks.onLoaded = onLoaded;
    callbacks.onFailed = onFailed;
    s_interstitialCallbacks[placementId] = callbacks;
}

+ (void)registerInterstitialShowForPlacementId:(NSString *)placementId onOpened:(dispatch_block_t)onOpened onClosed:(dispatch_block_t)onClosed onShowFailed:(BidscubeBridgeInterstitialFailed)onShowFailed onClicked:(dispatch_block_t)onClicked {
    ensureMaps();
    if (!placementId.length) return;
    BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[placementId] ?: [BidscubeBridgeInterstitialCallbacks new];
    callbacks.onOpened = onOpened;
    callbacks.onClosed = onClosed;
    callbacks.onShowFailed = onShowFailed;
    callbacks.onClicked = onClicked;
    s_interstitialCallbacks[placementId] = callbacks;
}

+ (void)registerVideoForPlacementId:(NSString *)placementId onLoaded:(BidscubeBridgeVideoLoaded)onLoaded onFailed:(BidscubeBridgeVideoFailed)onFailed {
    ensureMaps();
    if (!placementId.length) return;
    BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[placementId] ?: [BidscubeBridgeVideoCallbacks new];
    callbacks.onLoaded = onLoaded;
    callbacks.onFailed = onFailed;
    s_videoCallbacks[placementId] = callbacks;
}

+ (void)registerVideoShowForPlacementId:(NSString *)placementId onOpened:(dispatch_block_t)onOpened onClosed:(dispatch_block_t)onClosed onShowFailed:(BidscubeBridgeVideoFailed)onShowFailed onClicked:(dispatch_block_t)onClicked onStarted:(dispatch_block_t)onStarted onEnded:(dispatch_block_t)onEnded onRewarded:(dispatch_block_t)onRewarded {
    ensureMaps();
    if (!placementId.length) return;
    BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[placementId] ?: [BidscubeBridgeVideoCallbacks new];
    callbacks.onOpened = onOpened;
    callbacks.onClosed = onClosed;
    callbacks.onShowFailed = onShowFailed;
    callbacks.onClicked = onClicked;
    callbacks.onStarted = onStarted;
    callbacks.onEnded = onEnded;
    callbacks.onRewarded = onRewarded;
    s_videoCallbacks[placementId] = callbacks;
}

+ (void)registerNativeForPlacementId:(NSString *)placementId onLoaded:(BidscubeBridgeNativeLoaded)onLoaded onFailed:(BidscubeBridgeNativeFailed)onFailed {
    ensureMaps();
    if (placementId && onLoaded && onFailed)
        s_nativeCallbacks[placementId] = @[ onLoaded, onFailed ];
}

+ (BOOL)isInterstitialLoadedForPlacementId:(NSString *)placementId {
    ensureMaps();
    return placementId && [s_loadedInterstitialPlacements containsObject:placementId];
}

+ (void)clearInterstitialLoadedForPlacementId:(NSString *)placementId {
    [s_loadedInterstitialPlacements removeObject:placementId];
}

+ (BOOL)isVideoLoadedForPlacementId:(NSString *)placementId {
    ensureMaps();
    return placementId && [s_loadedVideoPlacements containsObject:placementId];
}

+ (void)clearVideoLoadedForPlacementId:(NSString *)placementId {
    [s_loadedVideoPlacements removeObject:placementId];
}

@end

static void safeNSString(const char *cPlacement, const char *cPayload, void (^block)(NSString *placementId, NSString *payload)) {
    NSString *pid = cPlacement ? [NSString stringWithUTF8String:cPlacement] : @"";
    NSString *payload = cPayload ? [NSString stringWithUTF8String:cPayload] : @"";
    dispatch_async(mainQueue(), ^{
        block(pid, payload);
    });
}

extern "C" {

void BidscubeLevelPlayBridgeOnImageAdmLoaded(const char *placementId, const char *adm) {
    safeNSString(placementId, adm, ^(NSString *pid, NSString *admStr) {
        ensureMaps();
        NSArray *arr = s_bannerCallbacks[pid];
        [s_bannerCallbacks removeObjectForKey:pid];
        BidscubeBridgeBannerLoaded onLoaded = arr.count >= 1 ? arr[0] : nil;
        if (onLoaded) onLoaded(admStr);
    });
}

void BidscubeLevelPlayBridgeOnImageAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        NSArray *arr = s_bannerCallbacks[pid];
        [s_bannerCallbacks removeObjectForKey:pid];
        BidscubeBridgeBannerFailed onFailed = arr.count >= 2 ? arr[1] : nil;
        if (onFailed) onFailed(err ?: @"Unknown error");
    });
}

void BidscubeLevelPlayBridgeOnInterstitialAdLoaded(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        ensureMaps();
        [s_loadedInterstitialPlacements addObject:pid];
        BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onLoaded) callbacks.onLoaded();
    });
}

void BidscubeLevelPlayBridgeOnInterstitialAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        [s_interstitialCallbacks removeObjectForKey:pid];
        if (callbacks.onFailed) callbacks.onFailed(err ?: @"Unknown error");
    });
}

void BidscubeLevelPlayBridgeOnInterstitialOpened(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onOpened) callbacks.onOpened();
    });
}

void BidscubeLevelPlayBridgeOnInterstitialClosed(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        [BidscubeLevelPlayBridgeObjC clearInterstitialLoadedForPlacementId:pid];
        BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onClosed) callbacks.onClosed();
        [s_interstitialCallbacks removeObjectForKey:pid];
    });
}

void BidscubeLevelPlayBridgeOnInterstitialShowFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        [BidscubeLevelPlayBridgeObjC clearInterstitialLoadedForPlacementId:pid];
        BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onShowFailed) callbacks.onShowFailed(err ?: @"Unknown error");
        [s_interstitialCallbacks removeObjectForKey:pid];
    });
}

void BidscubeLevelPlayBridgeOnInterstitialClicked(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidscubeBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onClicked) callbacks.onClicked();
    });
}

void BidscubeLevelPlayBridgeOnVideoAdmLoaded(const char *placementId, const char *adm) {
    (void)adm;
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        ensureMaps();
        [s_loadedVideoPlacements addObject:pid];
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onLoaded) callbacks.onLoaded();
    });
}

void BidscubeLevelPlayBridgeOnVideoAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        [s_videoCallbacks removeObjectForKey:pid];
        if (callbacks.onFailed) callbacks.onFailed(err ?: @"Unknown error");
    });
}

void BidscubeLevelPlayBridgeOnVideoAdOpened(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onOpened) callbacks.onOpened();
    });
}

void BidscubeLevelPlayBridgeOnVideoAdClosed(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        [BidscubeLevelPlayBridgeObjC clearVideoLoadedForPlacementId:pid];
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onClosed) callbacks.onClosed();
        [s_videoCallbacks removeObjectForKey:pid];
    });
}

void BidscubeLevelPlayBridgeOnVideoAdShowFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        [BidscubeLevelPlayBridgeObjC clearVideoLoadedForPlacementId:pid];
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onShowFailed) callbacks.onShowFailed(err ?: @"Unknown error");
        [s_videoCallbacks removeObjectForKey:pid];
    });
}

void BidscubeLevelPlayBridgeOnVideoAdClicked(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onClicked) callbacks.onClicked();
    });
}

void BidscubeLevelPlayBridgeOnVideoAdStarted(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onStarted) callbacks.onStarted();
    });
}

void BidscubeLevelPlayBridgeOnVideoAdEnded(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onEnded) callbacks.onEnded();
    });
}

void BidscubeLevelPlayBridgeOnVideoAdRewarded(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidscubeBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onRewarded) callbacks.onRewarded();
    });
}

void BidscubeLevelPlayBridgeOnNativeAdLoaded(const char *placementId, const char *json) {
    safeNSString(placementId, json, ^(NSString *pid, NSString *jsonStr) {
        ensureMaps();
        NSArray *arr = s_nativeCallbacks[pid];
        [s_nativeCallbacks removeObjectForKey:pid];
        BidscubeBridgeNativeLoaded onLoaded = arr.count >= 1 ? arr[0] : nil;
        if (onLoaded) onLoaded(jsonStr ?: @"{}");
    });
}

void BidscubeLevelPlayBridgeOnNativeAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        NSArray *arr = s_nativeCallbacks[pid];
        [s_nativeCallbacks removeObjectForKey:pid];
        BidscubeBridgeNativeFailed onFailed = arr.count >= 2 ? arr[1] : nil;
        if (onFailed) onFailed(err ?: @"Unknown error");
    });
}

} /* extern "C" */

void BidscubeLevelPlayBridgeSendToUnity(const char *method, const char *value) {
    NSString *m = method ? [NSString stringWithUTF8String:method] : @"";
    NSString *v = value ? [NSString stringWithUTF8String:value] : @"";
    [BidscubeLevelPlayBridgeObjC sendToUnity:m value:v];
}
