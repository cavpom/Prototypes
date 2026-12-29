using Assets.Scripts.Utils;
using System;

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

        public void Spin()
        {
            foreach (var reel in collection)
            {
                reel.Spin();
            }
        }
    }
}
