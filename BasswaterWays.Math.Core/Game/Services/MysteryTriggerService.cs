using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Services
{
    public sealed class MysteryTriggerService
    {
        private readonly IRandom random;
        private double[] probabilities = new double[ColorMasks.Count];

        public IReadOnlyDictionary<ColorMask, double> TriggerProbabilities { get; private set; }

        public MysteryTriggerService(IReadOnlyDictionary<ColorMask, double> config, IRandom random)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            SetTriggerProbabilities(config);
        }

        public void SetTriggerProbabilities(IReadOnlyDictionary<ColorMask, double> config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            var next = new double[ColorMasks.Count];
            var copy = new Dictionary<ColorMask, double>();
            foreach (var entry in config)
            {
                int index = (int)entry.Key;
                double chance = entry.Value;
                if (index >= next.Length || double.IsNaN(chance) || chance < 0 || chance > 1 ||
                    (entry.Key == ColorMask.None && chance != 0))
                    throw new ArgumentException($"Invalid trigger probability for {entry.Key}.", nameof(config));
                next[index] = chance;
                copy.Add(entry.Key, chance);
            }
            probabilities = next;
            TriggerProbabilities = new ReadOnlyDictionary<ColorMask, double>(copy);
        }

        public double GetTriggerProbability(ColorMask displayedMask)
        {
            int index = (int)displayedMask;
            return index < probabilities.Length ? probabilities[index] : 0;
        }

        public ColorMask Roll(ColorMask displayedMask)
        {
            double chance = GetTriggerProbability(displayedMask);
            return chance > 0 && random.NextDouble() < chance ? displayedMask : ColorMask.None;
        }
    }
}
