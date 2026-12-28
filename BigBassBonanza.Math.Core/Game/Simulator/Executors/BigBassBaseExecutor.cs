using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Simulator.Stats;

namespace Assets.Scripts.Simulator.Executors
{
    public class BigBassBaseExecutor : Executor
    {
        public new BigBassSlotModule Module => base.Module as BigBassSlotModule;
        public new BaseRoundInfo roundInfo => base.roundInfo as BaseRoundInfo;
        private Elesets elesets;
        private Reels reels;
        private GameField gameField;
        private Lines lines;

        public BigBassBaseExecutor(BigBassSlotModule module, BaseRoundInfo roundInfo) : base(module, roundInfo) { }

        public override void Init()
        {
            elesets = Module.elesets;
            reels = Module.reels;
            gameField = Module.gameField;
            lines = Module.lines;
            reels.GenerateSequences();
        }

        public override void PrepareSpin()
        {
            roundInfo.Reset();
            roundInfo.BaseConfigName = Module.Name;
            reels.ShuffleReelSequences();
        }

        public override void Spin()
        {
            reels.Spin();
            roundInfo.ScattersCount = Module.overlayService.PlaceScatters();
            Module.overlayService.PlaceFishPrizes(Module.fishSymbolFactory);
            for (int i = 0; i < lines.collection.Length; i++)
            {
                int key = lines.collection[i].GetElesetHash();
                if (!elesets.Collection.TryGetValue(key, out Eleset eleset)) continue;
                roundInfo.WinCombinations[i] = eleset.Combination;
                roundInfo.Winning += eleset.Combination.Multiplier;
                roundInfo.HasWildWin |= eleset.UsesWild;
                roundInfo.HasWildlessWin |= eleset.HasWildlessWin;
            }
            roundInfo.TriggeredScatterCombination =
                Module.combinations.GetScatterTriggeredCombination(roundInfo.ScattersCount);
        }
    }
}
