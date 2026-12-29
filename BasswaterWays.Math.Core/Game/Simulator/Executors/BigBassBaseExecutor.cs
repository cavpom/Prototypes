using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Simulator.Stats;

namespace Assets.Scripts.Simulator.Executors
{
    public class BigBassBaseExecutor : Executor
    {
        public new BigBassSlotModule Module => base.Module as BigBassSlotModule;
        public new BaseRoundInfo roundInfo => base.roundInfo as BaseRoundInfo;
        private Reels reels;
        private GameField gameField;
        private WaysEvaluator waysEvaluator;

        public BigBassBaseExecutor(BigBassSlotModule module, BaseRoundInfo roundInfo) : base(module, roundInfo) { }

        public override void Init()
        {
            reels = Module.reels;
            gameField = Module.gameField;
            waysEvaluator = new WaysEvaluator(gameField.Width, Module.combinations.waysCombinationsCollection);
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
            roundInfo.MarkerMask = Module.overlayService.PlaceMarkers();
            Module.overlayService.PlaceFishPrizes(Module.fishSymbolFactory);
            roundInfo.SetWayWins(waysEvaluator.Evaluate(gameField));
            roundInfo.TriggeredBonusMask = Module.mysteryTriggerService.Roll(roundInfo.MarkerMask);
        }
    }
}
