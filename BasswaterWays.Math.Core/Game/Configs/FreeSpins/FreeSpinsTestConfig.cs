using System.Collections.Generic;
using Assets.Scripts.Configs.MainGame;

namespace Assets.Scripts.Configs.FreeSpins
{
    public class FreeSpinsTestConfig : BaseDefaultConfig
    {
        private static readonly BaseTestConfig ReelReference = new BaseTestConfig();

        public override string Description => "Free spins without boosters";
        public override string[] ReelsConfig => ReelReference.ReelsConfig;

        // Row index = tier minus one. Column index = fishermen budget for the whole tier.
        public double[][] FisherCountWeightsByTier => new double[][]
        {
            new double[] { 0, 5, 15, 20, 30, 7 },
            new double[] { 5, 15, 25, 25, 15, 2 },
            new double[] { 8, 27, 35, 20, 8, 2 },
            new double[] { 12, 33, 33, 16, 5, 1 },
        };

        // Default fish profile, used when the field has no fishermen.
        public override Dictionary<double, double> FishPrizeWeights => new Dictionary<double, double>
        {
            { 1, 12 },
            { 2, 18 },
            { 3, 20 },
            { 5, 21 },
            { 10, 17 },
            { 25, 7 },
            { 50, 4 },
            { 100, 1 },
        };

        public Dictionary<double, double> FishPrizeWeightsWithFisher => new Dictionary<double, double>
        {
            { 1, 34 },
            { 2, 27 },
            { 3, 18 },
            { 5, 12 },
            { 10, 6 },
            { 25, 2 },
            { 50, 0.8 },
            { 100, 0.2 },
        };
    }
}
