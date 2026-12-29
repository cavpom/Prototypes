using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Services
{
    public sealed class OverlayService
    {
        private readonly GameField field;
        private readonly IRandom random;
        private readonly int[] reelIndices;
        private readonly MarkerSymbol[] markers = new MarkerSymbol[ColorMasks.Count];
        private readonly double[] countProbabilities = new double[4];
        private readonly WeightedArraySelector maskSelector;
        private double totalWeight;

        public IReadOnlyDictionary<ColorMask, double> MarkerMaskWeights { get; private set; }

        public OverlayService(GameField field, MarkerSymbol prototype, IRandom random)
        {
            this.field = field ?? throw new ArgumentNullException(nameof(field));
            if (prototype == null) throw new ArgumentNullException(nameof(prototype));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            if (field.Width <= 0 || field.Height <= 0) throw new ArgumentException("Field must not be empty.");
            reelIndices = new int[field.Width];
            for (int reel = 0; reel < reelIndices.Length; reel++) reelIndices[reel] = reel;
            for (int bit = (int)ColorMask.Red; bit <= (int)ColorMask.Blue; bit <<= 1)
                markers[bit] = new MarkerSymbol((ColorMask)bit, prototype.Index);
            maskSelector = new WeightedArraySelector(new double[] { 1 }, random);
            SetMarkerMaskWeights(new Dictionary<ColorMask, double> { { ColorMask.None, 1 } });
        }

        public void SetMarkerMaskWeights(IReadOnlyDictionary<ColorMask, double> source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            var weights = new double[ColorMasks.Count];
            var copy = new Dictionary<ColorMask, double>();
            double sum = 0;
            foreach (var entry in source)
            {
                double weight = entry.Value;
                if ((int)entry.Key >= weights.Length || double.IsNaN(weight) || double.IsInfinity(weight) ||
                    weight < 0 || (weight > 0 && entry.Key.CountColors() > field.Width))
                    throw new ArgumentException($"Invalid marker weight for {entry.Key}.", nameof(source));
                weights[(int)entry.Key] = weight;
                copy.Add(entry.Key, weight);
                sum += weight;
            }
            if (sum <= 0 || double.IsInfinity(sum))
                throw new ArgumentException("Marker weight sum must be finite and positive.", nameof(source));

            maskSelector.SetWeights(weights);
            MarkerMaskWeights = new ReadOnlyDictionary<ColorMask, double>(copy);
            totalWeight = sum;
            Array.Clear(countProbabilities, 0, countProbabilities.Length);
            for (int mask = 0; mask < weights.Length; mask++)
                countProbabilities[((ColorMask)mask).CountColors()] += weights[mask] / totalWeight;
        }

        public ColorMask PlaceMarkers()
        {
            var mask = (ColorMask)maskSelector.Select();
            int placed = 0;
            for (int bit = (int)ColorMask.Red; bit <= (int)ColorMask.Blue; bit <<= 1)
            {
                if (((int)mask & bit) == 0) continue;
                int selected = random.NextInt(placed, reelIndices.Length);
                int reel = reelIndices[selected];
                reelIndices[selected] = reelIndices[placed];
                reelIndices[placed++] = reel;
                int row = random.NextInt(field.Height);
                field.GetCell(reel, row).Symbol = markers[bit];
            }
            return mask;
        }

        public void PlaceFishPrizes(FishSymbolFactory factory)
        {
            foreach (Cell cell in field.cells)
            {
                if (cell.Symbol is FishSymbol) cell.Symbol = factory.GetFishSymbol();
            }
        }

        public double GetMarkerMaskProbability(ColorMask mask)
        {
            int index = (int)mask;
            return index < ColorMasks.Count ? maskSelector.Weights[index] / totalWeight : 0;
        }

        public double GetCountProbability(int count) =>
            count >= 0 && count < countProbabilities.Length ? countProbabilities[count] : 0;

        // Probability of one specific subset of reels, summed over all marker colors.
        public double GetReelMaskProbability(int markedReelCount)
        {
            double placements = Choose(field.Width, markedReelCount);
            return placements > 0 ? GetCountProbability(markedReelCount) / placements : 0;
        }

        private static double Choose(int n, int k)
        {
            if (k < 0 || k > n) return 0;
            k = Math.Min(k, n - k);
            double result = 1;
            for (int i = 1; i <= k; i++) result = result * (n - i + 1) / i;
            return result;
        }
    }
}
