using System;
using System.Collections.Generic;

namespace Assets.Scripts.Utils
{
	public class WeightedArraySelector
	{
		public double[] Weights { get; private set; }
		private double totalWeight;
		private IRandom random;

		public WeightedArraySelector(double[] weights, IRandom random)
		{
			this.random = random;
			SetWeights(weights);
		}

		public void SetWeights(double[] weights)
		{
			if (weights == null || weights.Length == 0)
				throw new ArgumentException("Weights must not be empty");

			totalWeight = 0;
			for (int i = 0; i < weights.Length; i++)
			{
				if (weights[i] < 0)
					throw new ArgumentException("Weight cannot be negative");

				totalWeight += weights[i];
			}

			if (totalWeight <= 0)
				throw new ArgumentException("Total weight must be greater than zero");

			Weights = weights;
		}

		public int Select()
		{
			double randomValue = random.NextDouble() * totalWeight;
			int lastIndex = -1;

			for (int i = 0; i < Weights.Length; i++)
			{
				lastIndex = i;
				randomValue -= Weights[i];
				if (randomValue < 0)
				{
					return i;
				}
			}

			return lastIndex;
		}

		public int Select(HashSet<int> exclude)
		{
			if (exclude == null || exclude.Count == 0) return Select();

			double availableWeight = GetAvailableWeight(exclude);
			double randomValue = random.NextDouble() * availableWeight;
			int lastIndex = -1;

			for (int i = 0; i < Weights.Length; i++)
			{
				if (exclude.Contains(i)) continue;

				lastIndex = i;
				randomValue -= Weights[i];
				if (randomValue < 0)
				{
					return i;
				}
			}

			return lastIndex;
		}

		public int Select(IEnumerable<int> exclude = null)
		{
			if (exclude == null) return Select();
			if (exclude is HashSet<int> excludeSet) return Select(excludeSet);

			double availableWeight = GetAvailableWeight(exclude);
			double randomValue = random.NextDouble() * availableWeight;
			int lastIndex = -1;

			for (int i = 0; i < Weights.Length; i++)
			{
				if (Contains(i, exclude)) continue;

				lastIndex = i;
				randomValue -= Weights[i];
				if (randomValue < 0)
				{
					return i;
				}
			}

			return lastIndex;
		}

		private double GetAvailableWeight(IEnumerable<int> exclude)
		{
			if (exclude == null) return totalWeight;
			if (exclude is HashSet<int> excludeSet) return GetAvailableWeight(excludeSet);

			double availableWeight = 0;
			for (int i = 0; i < Weights.Length; i++)
			{
				if (!Contains(i, exclude))
				{
					availableWeight += Weights[i];
				}
			}

			if (availableWeight <= 0)
				throw new ArgumentException("Available weight must be greater than zero");

			return availableWeight;
		}

		private double GetAvailableWeight(HashSet<int> exclude)
		{
			if (exclude == null || exclude.Count == 0) return totalWeight;

			double availableWeight = 0;
			for (int i = 0; i < Weights.Length; i++)
			{
				if (!exclude.Contains(i))
				{
					availableWeight += Weights[i];
				}
			}

			if (availableWeight <= 0)
				throw new ArgumentException("Available weight must be greater than zero");

			return availableWeight;
		}

		private bool Contains(int index, IEnumerable<int> collection)
		{
			if (collection == null) return false;

			foreach (var item in collection)
			{
				if (item == index) return true;
			}

			return false;
		}
	}
}
