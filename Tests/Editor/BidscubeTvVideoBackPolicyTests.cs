using BidscubeSDK.Mediation;
using NUnit.Framework;

namespace BidscubeSDK.LevelPlay.Tests
{
    public sealed class BidscubeTvVideoBackPolicyTests
    {
        [Test]
        public void RewardedBackBeforeEndAsksToForfeit()
        {
            Assert.AreEqual(
                BidscubeTvVideoBackPolicy.Action.ConfirmRewardForfeit,
                BidscubeTvVideoBackPolicy.OnMenu(rewarded: true, canClose: false, canSkip: true));
        }

        [Test]
        public void RewardedBackAfterCompleteCloses()
        {
            Assert.AreEqual(
                BidscubeTvVideoBackPolicy.Action.Close,
                BidscubeTvVideoBackPolicy.OnMenu(rewarded: true, canClose: true, canSkip: false));
        }

        [Test]
        public void InterstitialBackBeforeSkipIsIgnored()
        {
            Assert.AreEqual(
                BidscubeTvVideoBackPolicy.Action.Ignore,
                BidscubeTvVideoBackPolicy.OnMenu(rewarded: false, canClose: false, canSkip: false));
        }

        [Test]
        public void InterstitialBackSkipsWhenSkipIsArmed()
        {
            Assert.AreEqual(
                BidscubeTvVideoBackPolicy.Action.Skip,
                BidscubeTvVideoBackPolicy.OnMenu(rewarded: false, canClose: false, canSkip: true));
        }

        [Test]
        public void ImpressionStaysAfterTheFirstFrame()
        {
            Assert.IsFalse(BidscubeTvVideoBackPolicy.ImpressionRemains(presentationStarted: false));
            Assert.IsTrue(BidscubeTvVideoBackPolicy.ImpressionRemains(presentationStarted: true));
        }

        [Test]
        public void RewardRequiresNaturalCompletion()
        {
            Assert.IsFalse(BidscubeTvVideoBackPolicy.ShouldGrantReward(rewarded: true, completedNaturally: false));
            Assert.IsTrue(BidscubeTvVideoBackPolicy.ShouldGrantReward(rewarded: true, completedNaturally: true));
            Assert.IsFalse(BidscubeTvVideoBackPolicy.ShouldGrantReward(rewarded: false, completedNaturally: true));
        }

        [Test]
        public void BackgroundBeforeFirstFrameAborts()
        {
            Assert.AreEqual(
                BidscubeTvVideoBackPolicy.BackgroundAction.AbortBeforePresentation,
                BidscubeTvVideoBackPolicy.OnBackground(presentationStarted: false, completedNaturally: false));
        }

        [Test]
        public void BackgroundAfterStartKeepsImpressionAndWithholdsReward()
        {
            Assert.AreEqual(
                BidscubeTvVideoBackPolicy.BackgroundAction.PauseWithoutRevokingImpression,
                BidscubeTvVideoBackPolicy.OnBackground(presentationStarted: true, completedNaturally: false));
            Assert.IsTrue(BidscubeTvVideoBackPolicy.ImpressionRemains(presentationStarted: true));
            Assert.IsFalse(BidscubeTvVideoBackPolicy.ShouldGrantReward(rewarded: true, completedNaturally: false));
        }

        [Test]
        public void SelectIsNotBack()
        {
            Assert.IsFalse(BidscubeMenuInput.IsBack(new BidscubeMenuInput.Sample(escape: false, cancel: false, select: true)));
            Assert.IsTrue(BidscubeMenuInput.IsBack(new BidscubeMenuInput.Sample(escape: true, cancel: false, select: false)));
            Assert.IsTrue(BidscubeMenuInput.IsBack(new BidscubeMenuInput.Sample(escape: false, cancel: true, select: true)));
        }
    }
}
