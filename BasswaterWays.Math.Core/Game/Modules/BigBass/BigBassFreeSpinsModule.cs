using System;
using System.Collections.Generic;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Services;

namespace Assets.Scripts.Modules.BigBass
{
    public sealed class BigBassFreeSpinsModule : BigBassFieldModule
    {
        public int FreeSpinsPerTier = 10;
        public int[] CollectMultipliersByTier = new[] { 1, 2, 3, 10 };
		public FisherScheduler fisherScheduler;
        public FishSymbolFactory fishWithoutFisher;
        public FishSymbolFactory fishWithFisher;

        public BigBassFreeSpinsModule(string name, string description) : base(name, description) { }

        public override void Calculate()
        {
            reels.GenerateSequences();
            foreach (Reel reel in reels.collection)
                foreach (Symbol symbol in reel.sequence)
                    if (symbol.IsMarker) throw new InvalidOperationException("Free spins reels cannot contain markers.");
        }
    }
}
