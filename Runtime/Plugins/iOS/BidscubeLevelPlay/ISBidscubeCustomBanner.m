//
// ISBidscubeCustomBanner.m
// Banner: Unity loads ADM → WKWebView → LevelPlay delegate.
//

#import "BidscubeLevelPlayBridge.h"
#import "BidscubeLevelPlayISAdapterHelpers.h"
#import <UIKit/UIKit.h>
#import <WebKit/WebKit.h>

#if BIDSCUBE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidscubeCustomBanner : ISBaseBanner
@end

@implementation ISBidscubeCustomBanner

- (void)loadAdWithAdData:(ISAdData *)adData
          viewController:(UIViewController *)viewController
                    size:(ISBannerSize *)size
                delegate:(id<ISBannerAdDelegate>)delegate {
    (void)viewController;
    (void)size;
    NSString *placementId = BidscubeLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidscubeLPNotifyLoadFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISBannerAdDelegate> wDelegate = delegate;
    [BidscubeLevelPlayBridgeObjC registerBannerForPlacementId:placementId
                                                     onLoaded:^(NSString *adm) {
        BidscubeLPRunOnMain(^{
            WKWebView *webView = [[WKWebView alloc] initWithFrame:CGRectZero configuration:[WKWebViewConfiguration new]];
            NSString *html = [NSString stringWithFormat:@"<!DOCTYPE html><html><head><meta charset='UTF-8'><meta name='viewport' content='width=device-width,initial-scale=1'></head><body style='margin:0;padding:0'>%@</body></html>", adm ?: @""];
            [webView loadHTMLString:html baseURL:nil];
            if ([wDelegate respondsToSelector:@selector(adDidLoadWithView:)]) {
                [wDelegate adDidLoadWithView:webView];
            }
            if ([wDelegate respondsToSelector:@selector(adDidOpen)]) {
                [wDelegate adDidOpen];
            }
        });
    }
                                                    onFailed:^(NSString *error) {
        BidscubeLPNotifyLoadFailedNoFill(wDelegate, error);
    }];
    BidscubeLevelPlayBridgeSendToUnity("GetImageAdView", placementId.UTF8String);
}

- (void)destroyAdWithAdData:(ISAdData *)adData {
    (void)adData;
}

@end

#else

@interface ISBidscubeCustomBanner : NSObject
@end
@implementation ISBidscubeCustomBanner
@end

#endif
