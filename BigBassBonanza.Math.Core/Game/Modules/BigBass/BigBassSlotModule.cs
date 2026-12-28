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
		public Elesets elesets;
		public Reels reels;
        public GameField gameField;
        public Lines lines;
        public OverlayService overlayService;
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
            if (elesets == null) return;
            Scatter scatter = symbols.GetScatter();
            for (int i = 0; i < reels.collection.Length; i++)
                if (reels.collection[i].GetProbability(scatter) != 0)
                    throw new InvalidOperationException("Scatter must have zero weight on reels; use ScatterCountWeights.");
			reels.GenerateSequences();
			foreach (var eleset in elesets.Collection)
            {
                double probability = reels.GetProbability(eleset.Value);
                eleset.Value.BaseProbability = probability;
                eleset.Value.ConditionalProbability = overlayService.GetLineMaskProbability(eleset.Value.ScattersCount);
            }
            foreach (var eleset in elesets.ReelCountCollection)
            {
                eleset.Value.BaseProbability = overlayService.GetReelCountProbability(eleset.Value);
                eleset.Value.ConditionalProbability = 1;
            }
            combinations.Recalculate();
            RTP = 0;
            foreach (var combination in combinations.lineCombinationsCollection)
                RTP += combination.BetPerLinePayout;
            Logger.Log($"Recalculate time {(DateTime.Now - st).TotalMilliseconds}ms");
        }
    }
}
