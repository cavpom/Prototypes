using System;
using System.Collections.Generic;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Services
{
    public sealed class OverlayService
    {
        private readonly GameField field;
        private readonly Scatter scatter;
        private readonly IRandom random;
        private readonly int[] reelIndices;
        private readonly double[] countProbabilities;
        private readonly double[] lineMaskProbabilities;
        private readonly WeightedArraySelector scatterCountSelector;
        private double[] weights;

        public IReadOnlyList<double> ScatterCountWeights => weights;

        public OverlayService(GameField field, Scatter scatter, IRandom random)
        {
            this.field = field ?? throw new ArgumentNullException(nameof(field));
            this.scatter = scatter ?? throw new ArgumentNullException(nameof(scatter));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            if (field.Width <= 0 || field.Height <= 0) throw new ArgumentException("Field must not be empty.");
            reelIndices = new int[field.Width];
            for (int i = 0; i < reelIndices.Length; i++) reelIndices[i] = i;
            countProbabilities = new double[field.Width + 1];
            lineMaskProbabilities = new double[field.Width + 1];
            scatterCountSelector = new WeightedArraySelector(new double[] { 1 }, random);
            SetScatterCountWeights(new double[] { 1 });
        }

        public void SetScatterCountWeights(IReadOnlyList<double> source)
        {
            if (source == null || source.Count == 0 || source.Count > field.Width + 1)
                throw new ArgumentException("Scatter weights must have 1..width+1 entries.", nameof(source));
            var copy = new double[field.Width + 1];
            double sum = 0;
            for (int i = 0; i < source.Count; i++)
            {
                double weight = source[i];
                if (double.IsNaN(weight) || double.IsInfinity(weight) || weight < 0)
                    throw new ArgumentException("Scatter weights must be finite and nonnegative.", nameof(source));
                copy[i] = weight;
                sum += weight;
            }
            if (sum <= 0 || double.IsInfinity(sum))
                throw new ArgumentException("Scatter weight sum must be finite and positive.", nameof(source));
            weights = copy;
            scatterCountSelector.SetWeights(copy);
            for (int i = 0; i < weights.Length; i++)
            {
                countProbabilities[i] = weights[i] / sum;
            }
            RecalculateLineMasks();
        }

        // Call after reels.Spin(): the ordinary strips must contain no scatters.
        public int PlaceScatters()
        {
            int count = scatterCountSelector.Select();
            for (int i = 0; i < count; i++)
            {
                int selected = random.NextInt(i, reelIndices.Length);
                int reel = reelIndices[selected];
                reelIndices[selected] = reelIndices[i];
                reelIndices[i] = reel;
                int row = random.NextInt(field.Height);
                field.GetCell(reel, row).Symbol = scatter;
            }
            return count;
        }

        public void PlaceFishPrizes(FishSymbolFactory factory)
        {
            foreach (Cell cell in field.cells)
            {
                if (cell.Symbol is FishSymbol) cell.Symbol = factory.GetFishSymbol();
            }
        }

        public double GetCountProbability(int count)
        {
            return count >= 0 && count < countProbabilities.Length ? countProbabilities[count] : 0;
        }

        // One specific mask on a line containing one cell per reel, not all masks of this size.
        public double GetLineMaskProbability(int countOnLine)
        {
            return countOnLine >= 0 && countOnLine < lineMaskProbabilities.Length
                ? lineMaskProbabilities[countOnLine] : 0;
        }

        public double GetReelCountProbability(ReelCountEleset eleset)
        {
            if (!eleset.Symbol.IsScatter || eleset.CountsByReel.Length != field.Width) return 0;
            for (int i = 0; i < eleset.CountsByReel.Length; i++)
                if (eleset.CountsByReel[i] < 0 || eleset.CountsByReel[i] > 1) return 0;
            return GetCountProbability(eleset.TotalCount) / Choose(field.Width, eleset.TotalCount);
        }

        private void RecalculateLineMasks()
        {
            for (int m = 0; m <= field.Width; m++)
            {
                double probability = 0;
                for (int k = m; k <= field.Width; k++)
                {
                    double ways = Choose(field.Width - m, k - m) * Math.Pow(field.Height - 1, k - m);
                    double totalWays = Choose(field.Width, k) * Math.Pow(field.Height, k);
                    probability += countProbabilities[k] * ways / totalWays;
                }
                lineMaskProbabilities[m] = probability;
            }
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
