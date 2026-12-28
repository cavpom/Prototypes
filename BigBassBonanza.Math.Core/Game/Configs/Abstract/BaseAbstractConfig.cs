using System.Collections.Generic;

namespace Assets.Scripts.Configs.Abstract
{
    public class BaseAbstractConfig : AbstractConfig
    {
        public virtual int BET_FACTOR => 1;
        public virtual string[] Symbols => null;
        public virtual Dictionary<string, double> Combinations => null;
        public virtual string DefaultReelGroups => null;
        public virtual string[] ReelsConfig => null;
        public virtual Dictionary<int, string[]> ReelAllowedSymbols => null;
        public virtual bool ShuffleReelSequences => false;
        public virtual int[][] LineGeometry => null;
        public virtual double[] ScatterCountWeights => new double[] { 1 };
        public virtual Dictionary<double, double> FishPrizeWeights => null;
    }
}
