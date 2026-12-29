using System;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Services
{
    public sealed class FisherScheduler
    {
        public const int MaxFishersPerSpin = 2;
        private readonly WeightedArraySelector[] budgetByTier;
        private readonly IRandom random;
        private bool tierStarted;

        public int RemainingFishers { get; private set; }

        public FisherScheduler(double[][] weightsByTier, int spinsPerTier, IRandom random)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            if (weightsByTier == null || weightsByTier.Length == 0)
                throw new ArgumentException("At least one tier is required.", nameof(weightsByTier));
            if (spinsPerTier <= 0 || spinsPerTier > int.MaxValue / MaxFishersPerSpin)
                throw new ArgumentOutOfRangeException(nameof(spinsPerTier));

            int maxBudget = spinsPerTier * MaxFishersPerSpin;
            budgetByTier = new WeightedArraySelector[weightsByTier.Length];
            for (int tier = 0; tier < weightsByTier.Length; tier++)
            {
                double[] weights = weightsByTier[tier];
                if (weights == null) throw new ArgumentException($"Tier {tier + 1} has no fisher weights.", nameof(weightsByTier));
                double sum = 0;
                int lastPossibleBudget = -1;
                for (int count = 0; count < weights.Length; count++)
                {
                    double weight = weights[count];
                    if (double.IsNaN(weight) || double.IsInfinity(weight) || weight < 0 || (weight > 0 && count > maxBudget))
                        throw new ArgumentException($"Invalid fisher weight for tier {tier + 1}, budget {count}.", nameof(weightsByTier));
                    if (weight > 0) lastPossibleBudget = count;
                    sum += weight;
                }
                if (sum <= 0 || double.IsInfinity(sum))
                    throw new ArgumentException($"Tier {tier + 1} must have a finite positive total weight.", nameof(weightsByTier));

                var activeWeights = new double[lastPossibleBudget + 1];
                Array.Copy(weights, activeWeights, activeWeights.Length);
                budgetByTier[tier] = new WeightedArraySelector(activeWeights, random);
            }
        }

        public int StartTier(int tierIndex)
        {
            if (tierIndex < 0 || tierIndex >= budgetByTier.Length)
                throw new ArgumentOutOfRangeException(nameof(tierIndex));
            RemainingFishers = budgetByTier[tierIndex].Select();
            tierStarted = true;
            return RemainingFishers;
        }

        // remainingSpins includes the current spin. Extra spins increase the slots for subsequent draws.
        public int TakeForSpin(int remainingSpins)
        {
            if (!tierStarted) throw new InvalidOperationException("Start the tier before drawing fishermen.");
            if (remainingSpins <= 0 || remainingSpins > int.MaxValue / MaxFishersPerSpin)
                throw new ArgumentOutOfRangeException(nameof(remainingSpins));

            int remainingSlots = remainingSpins * MaxFishersPerSpin;
            if (RemainingFishers > remainingSlots)
                throw new InvalidOperationException("The remaining fishermen exceed the available slots.");

            int placed = 0;
            for (int slot = 0; slot < MaxFishersPerSpin && RemainingFishers > 0; slot++, remainingSlots--)
            {
                if (random.NextInt(remainingSlots) >= RemainingFishers) continue;
                RemainingFishers--;
                placed++;
            }
            return placed;
        }
    }
}
