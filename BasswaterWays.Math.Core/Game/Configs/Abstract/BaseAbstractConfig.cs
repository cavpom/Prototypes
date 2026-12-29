using System.Collections.Generic;
using Assets.Scripts.Model.Base;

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
        public virtual IReadOnlyDictionary<ColorMask, double> MarkerMaskWeights =>
            new Dictionary<ColorMask, double> { { ColorMask.None, 1 } };
        public virtual IReadOnlyDictionary<ColorMask, double> TriggerProbabilityByMask =>
            new Dictionary<ColorMask, double>();
        public virtual Dictionary<double, double> FishPrizeWeights => null;
    }
}
