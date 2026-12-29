using System.Collections.Generic;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Model.Base
{
    public class Combinations
    {
        public readonly List<Combination> waysCombinationsCollection = new List<Combination>();
        public readonly List<Combination> sortedCollection = new List<Combination>();

        public void Add(Combination combination)
        {
            combination.Index = waysCombinationsCollection.Count;
            waysCombinationsCollection.Add(combination);
        }

        public void Prepare()
        {
            Logger.Log("Preparing Combinations...");
            sortedCollection.Clear();
            sortedCollection.AddRange(waysCombinationsCollection);
            sortedCollection.Sort((a, b) =>
            {
                int compare = a.Symbol.Index.CompareTo(b.Symbol.Index);
                return compare != 0 ? compare : b.Quantity.CompareTo(a.Quantity);
            });
        }
    }
}
