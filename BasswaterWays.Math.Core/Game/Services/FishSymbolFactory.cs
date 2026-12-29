using System;
using System.Collections.Generic;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Services
{
    public sealed class FishSymbolFactory
    {
        private readonly FishSymbol prototype;
        private readonly WeightedCollectionSelector<double> prizeSelector;

        public IReadOnlyDictionary<double, double> PrizeWeights => prizeSelector.Weights;

        public FishSymbolFactory(FishSymbol prototype, Dictionary<double, double> prizeWeights, IRandom random)
        {
            this.prototype = prototype ?? throw new ArgumentNullException(nameof(prototype));
            prizeSelector = new WeightedCollectionSelector<double>(prizeWeights, random);
        }

        public void SetPrizeWeights(Dictionary<double, double> weights) => prizeSelector.SetWeights(weights);

        public FishSymbol GetFishSymbol()
        {
            return new FishSymbol(prototype.Id, prototype.Index, prizeSelector.Select());
        }
    }
}
