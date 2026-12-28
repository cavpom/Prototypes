using Assets.Scripts.Utils;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public class Combinations
    {
        public List<Combination> lineCombinationsCollection = new List<Combination>();
        public readonly List<ScatterCombination> ScatterCollection = new List<ScatterCombination>();
		public List<ReelCountCombination> countCombinationsCollection = new List<ReelCountCombination>();
		public List<Combination> sortedCollection = new List<Combination>();

        public void Add(Combination combination)
        {
			combination.Index = lineCombinationsCollection.Count + countCombinationsCollection.Count + ScatterCollection.Count;
			if (combination is ScatterCombination scatterCombination)
            {
                ScatterCollection.Add(scatterCombination);
            }
			else if (combination is ReelCountCombination reelCountCombination)
            {
				countCombinationsCollection.Add(reelCountCombination);
            }
            else
            {
                lineCombinationsCollection.Add(combination);
            }
        }

        public void Prepare()
        {
            Logger.Log("Preparing Combinations...");
            ScatterCollection.Sort((a, b) => b.Quantity.CompareTo(a.Quantity));
            lineCombinationsCollection.Sort((Combination a, Combination b) =>
            {
                int compare = b.Multiplier.CompareTo(a.Multiplier);
                if (compare == 0) compare = a.Symbol.Index.CompareTo(b.Symbol.Index);
                return compare;
            });
            sortedCollection = lineCombinationsCollection.ToList();
            sortedCollection.Sort((Combination a, Combination b) =>
            {
                int compare = a.Symbol.Index.CompareTo(b.Symbol.Index);
                if (compare == 0) compare = b.Quantity.CompareTo(a.Quantity);
                return compare;
            });
			sortedCollection.AddRange(ScatterCollection);
			sortedCollection.AddRange(countCombinationsCollection);

		}

        public Combination GetTriggeredCombination(Eleset eleset)
        {
            foreach (var combination in lineCombinationsCollection)
            {
                if (combination.IsTriggers(eleset.Symbols))
                {
                    return combination;
                }
            }
			return null;
		}

        public Combination GetTriggeredCombination(Symbol[] symbols)
        {
            foreach (var combination in lineCombinationsCollection)
            {
                if (combination.IsTriggers(symbols))
                {
                    return combination;
                }
            }
            return null;
        }

		public Combination GetTriggeredWildlessCombination(Symbol[] symbols)
		{
			foreach (var combination in lineCombinationsCollection)
			{
				if (combination.IsWildlessTriggers(symbols))
				{
					return combination;
				}
			}
			return null;
		}

        public ScatterCombination GetScatterTriggeredCombination(int scatterCount)
        {
            foreach (ScatterCombination combination in ScatterCollection)
            {
                if (combination.IsTriggers(scatterCount)) return combination;
            }
            return null;
        }

		public IEnumerable<ReelCountCombination> GetTriggeredReelCountCombinations(ReelCountEleset eleset)
		{
			foreach (var combination in countCombinationsCollection)
			{
				if (combination.IsTriggers(eleset))
				{
					yield return combination;
				}
			}
		}

		public void Recalculate()
        {
            foreach(var combination in sortedCollection)
            {
                combination.Recalculate();
            }
        }

    }
}
