//
// ISBidscubeCustomAdapter.m
// LevelPlay base adapter — versions from BidscubeLevelPlayAdapterShared.h (1.0.3).
//

#import "BidscubeLevelPlayBridge.h"
#import "../BidscubeLevelPlayAdapterShared.h"

#if BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidscubeCustomAdapter : ISBaseNetworkAdapter
@end

@implementation ISBidscubeCustomAdapter

- (void)initWithAdData:(ISAdData *)adData delegate:(id<ISNetworkInitializationDelegate>)delegate {
    (void)adData;
    if (delegate && [delegate respondsToSelector:@selector(onInitDidSucceed)]) {
        [delegate onInitDidSucceed];
    }
}

- (NSString *)networkSDKVersion {
    return kBidscubeLP_NetworkSdkVersion;
}

- (NSString *)adapterVersion {
    return kBidscubeLP_AdapterVersion;
}

@end

#else

@interface ISBidscubeCustomAdapter : NSObject
@end
@implementation ISBidscubeCustomAdapter
@end

#endif
