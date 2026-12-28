using Assets.Scripts.Utils;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Model.Base
{
    public class Reels
    {
        public Reel[] collection;
        public bool ShuffleSequences { get; set; }
        private IRandom random;

        public Reels(Reel[] reels, IRandom random)
        {
            collection = reels ?? throw new ArgumentNullException(nameof(reels));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public void GenerateSequences()
        {
            foreach (var reel in collection)
            {
				reel.GenerateSequenceIfDirty();
            }
        }

        public void ShuffleReelSequences()
        {
            if (!ShuffleSequences) return;

			for (int i = collection.Length - 1; i > 0; i--)
            {
				int n = random.NextInt(i + 1);
                (collection[i].sequence, collection[n].sequence) = (collection[n].sequence, collection[i].sequence);
			}
        }

        public double GetProbability(Eleset eleset)
        {
            if (eleset.Symbols.Length != collection.Length)
            {
                Logger.Error("Eleset length mismatch!");
                return 0;
            }

            double probability = 1.0;
            for (int i = 0; i < collection.Length; i++)
            {
                // The overwritten symbol is unconstrained underneath an overlay scatter.
                if (eleset.Symbols[i].IsScatter) continue;
                probability *= collection[i].GetProbability(eleset.Symbols[i]);
            }
            return probability;
        }

        public double GetProbability(ReelCountEleset eleset)
        {
            if (eleset.CountsByReel.Length != collection.Length)
            {
                Logger.Error("ReelCountEleset length mismatch!");
                return 0;
            }

            double probability = 1.0;
            for (int i = 0; i < collection.Length; i++)
            {
                probability *= collection[i].GetVisibleCountProbability(eleset.Symbol, eleset.CountsByReel[i]);
            }
            return probability;
        }

        public void Spin()
        {
            foreach (var reel in collection)
            {
                reel.Spin();
            }
        }
    }
}
