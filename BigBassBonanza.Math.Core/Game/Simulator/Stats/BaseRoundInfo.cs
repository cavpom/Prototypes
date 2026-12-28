using System;
using Assets.Scripts.Model.Base;

namespace Assets.Scripts.Simulator.Stats
{
    public class BaseRoundInfo : RoundInfo
    {
        public string BaseConfigName;
        public Combination[] WinCombinations;
        public int ScattersCount;
        public ScatterCombination TriggeredScatterCombination;
        public bool HasWildWin;
        public bool HasWildlessWin;

        public BaseRoundInfo(int linesCount)
        {
            WinCombinations = new Combination[linesCount];
        }

        public override void Reset()
        {
            base.Reset();
            BaseConfigName = null;
            ScattersCount = 0;
            TriggeredScatterCombination = null;
            HasWildWin = false;
            HasWildlessWin = false;
            Array.Clear(WinCombinations, 0, WinCombinations.Length);
        }
    }
}
