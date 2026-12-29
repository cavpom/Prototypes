using Assets.Scripts.Model.Base;

namespace Assets.Scripts.Services
{
    internal static class WaysAnalytics
    {
        public static double Calculate(Reels reels, int height, Combinations combinations, OverlayService overlay)
        {
            int width = reels.collection.Length;
            var masks = new double[1 << width];
            foreach (Combination combination in combinations.sortedCollection)
                combination.SetStatistics(0, 0);

            for (int mask = 0; mask < masks.Length; mask++)
            {
                int markedReels = 0;
                for (int reel = 0; reel < width; reel++)
                    markedReels += (mask >> reel) & 1;
                masks[mask] = overlay.GetReelMaskProbability(markedReels);
            }

            // The fixed-strip calculation assumes each strip stays on its assigned reel.
            if (reels.ShuffleSequences) return 0;

            var profiles = new WindowProfile[width];
            double rtp = 0;
            foreach (Combination combination in combinations.waysCombinationsCollection)
            {
                for (int reel = 0; reel < width; reel++)
                    profiles[reel] = WindowProfile.FromStrip(reels.collection[reel].sequence, height,
                        combination.Symbol.Index, reel != 0 && combination.Wildable);

                double hitProbability = 0;
                double expectedWays = 0;
                for (int mask = 0; mask < masks.Length; mask++)
                {
                    if (masks[mask] == 0) continue;
                    int length = combination.Quantity;
                    double end = length == width ? 1 : profiles[length].Empty((mask & (1 << length)) != 0);
                    double hit = end;
                    double ways = end;
                    for (int reel = 0; reel < length; reel++)
                    {
                        bool marked = (mask & (1 << reel)) != 0;
                        hit *= 1 - profiles[reel].Empty(marked);
                        ways *= profiles[reel].Mean(marked);
                    }
                    hitProbability += masks[mask] * hit;
                    expectedWays += masks[mask] * ways;
                }
                combination.SetStatistics(hitProbability, expectedWays);
                rtp += combination.Payout;
            }
            return rtp;
        }

        private readonly struct WindowProfile
        {
            private readonly double mean;
            private readonly double empty;
            private readonly double meanWithOverlay;
            private readonly double emptyWithOverlay;

            private WindowProfile(double mean, double empty, double one, int height)
            {
                this.mean = mean;
                this.empty = empty;
                meanWithOverlay = mean * (height - 1) / height;
                emptyWithOverlay = empty + one / height;
            }

            public double Mean(bool marked) => marked ? meanWithOverlay : mean;
            public double Empty(bool marked) => marked ? emptyWithOverlay : empty;

            public static WindowProfile FromStrip(Symbol[] strip, int height, int symbolIndex, bool useWild)
            {
                int Matches(Symbol symbol) =>
                    !symbol.IsEmpty && !symbol.IsMarker && (symbol.IsWild ? useWild : symbol.Index == symbolIndex) ? 1 : 0;

                int count = 0;
                for (int row = 0; row < height; row++) count += Matches(strip[row % strip.Length]);
                long total = 0;
                int zero = 0;
                int one = 0;
                for (int stop = 0; stop < strip.Length; stop++)
                {
                    total += count;
                    if (count == 0) zero++;
                    if (count == 1) one++;
                    count -= Matches(strip[stop]);
                    count += Matches(strip[(stop + height) % strip.Length]);
                }
                return new WindowProfile((double)total / strip.Length, (double)zero / strip.Length,
                    (double)one / strip.Length, height);
            }
        }
    }
}
