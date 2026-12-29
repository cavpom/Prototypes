using Assets.Scripts.Utils;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Services;
using System;

namespace Assets.Scripts.Modules.BigBass
{
    public class BigBassSlotModule : SlotModule
    {
		public Symbols symbols;
        public Combinations combinations;
		public Reels reels;
        public GameField gameField;
        public OverlayService overlayService;
        public MysteryTriggerService mysteryTriggerService;
        public FishSymbolFactory fishSymbolFactory;

        public BigBassSlotModule(string name, string description = null) : base(name, description) { }

        public override void Initialize()
        {
            Logger.Log("Initialize");
        }

        public override void Calculate()
        {
            DateTime st = DateTime.Now;
            base.Calculate();
            Symbol marker = symbols.Get(MarkerSymbol.SymbolId);
            for (int i = 0; i < reels.collection.Length; i++)
                if (reels.collection[i].GetProbability(marker) != 0)
                    throw new InvalidOperationException("Markers must have zero weight on reels; use MarkerMaskWeights.");
            reels.GenerateSequences();
            RTP = WaysAnalytics.Calculate(reels, gameField.Height, combinations, overlayService);
            Logger.Log($"Recalculate time {(DateTime.Now - st).TotalMilliseconds}ms");
        }
    }
}
