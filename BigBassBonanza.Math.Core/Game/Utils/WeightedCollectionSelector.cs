using System;
using System.Collections.Generic;

namespace Assets.Scripts.Utils
{
	public class WeightedCollectionSelector<T>
	{
		public Dictionary<T, double> Weights { get; private set; }
		private double totalWeight;
		private IRandom random;

		public WeightedCollectionSelector(Dictionary<T, double> weights, IRandom random)
		{
			this.random = random;
			SetWeights(weights);

		}

		public void SetWeights(Dictionary<T, double> weights)
		{
			totalWeight = 0;
			foreach (var pair in weights)
			{
				if (pair.Value < 0)
					throw new ArgumentException("Weight cannot be negative");

				totalWeight += pair.Value;
			}
			if (totalWeight <= 0)
				throw new ArgumentException("Total weight must be greater than zero");

			Weights = new Dictionary<T, double>(weights);
		}

		public T Select()
		{
			double randomValue = random.NextDouble() * totalWeight;
			T lastValue = default(T);
			foreach (var pair in Weights)
			{
				lastValue = pair.Key;
				randomValue -= pair.Value;
				if (randomValue <= 0)
				{
					return pair.Key;
				}
			}

			return lastValue;
		}

		public T Select(HashSet<T> exclude)
		{
			if (exclude == null || exclude.Count == 0) return Select();

			double availableWeight = GetAvailableWeight(exclude);
			double randomValue = random.NextDouble() * availableWeight;
			T lastValue = default(T);
			foreach (var pair in Weights)
			{
				if (exclude.Contains(pair.Key)) continue;

				lastValue = pair.Key;
				randomValue -= pair.Value;
				if (randomValue <= 0)
				{
					return pair.Key;
				}
			}

			return lastValue;
		}

		public T Select(IEnumerable<T> exclude = null)
		{
			if (exclude == null) return Select();
			if (exclude is HashSet<T> excludeSet) return Select(excludeSet);

			double availableWeight = GetAvailableWeight(exclude);
			double randomValue = random.NextDouble() * availableWeight;
			T lastValue = default(T);
			foreach (var pair in Weights)
			{
				if (Contains(pair.Key, exclude)) continue;

				lastValue = pair.Key;
				randomValue -= pair.Value;
				if (randomValue <= 0)
				{
					return pair.Key;
				}
			}

			return lastValue;
		}

		public T SelectFromAllowed(IEnumerable<T> allowed)
		{
			double availableWeight = GetAllowedWeight(allowed);
			double randomValue = random.NextDouble() * availableWeight;
			T lastValue = default(T);
			foreach (var pair in Weights)
			{
				if (!Contains(pair.Key, allowed)) continue;

				lastValue = pair.Key;
				randomValue -= pair.Value;
				if (randomValue <= 0)
				{
					return pair.Key;
				}
			}

			return lastValue;
		}

		private double GetAvailableWeight(IEnumerable<T> exclude)
		{
			if (exclude == null) return totalWeight;
			if (exclude is HashSet<T> excludeSet) return GetAvailableWeight(excludeSet);

			double availableWeight = 0;
			foreach (var pair in Weights)
			{
				if (!Contains(pair.Key, exclude))
				{
					availableWeight += pair.Value;
				}
			}

			if (availableWeight <= 0)
				throw new ArgumentException("Available weight must be greater than zero");

			return availableWeight;
		}

		private double GetAvailableWeight(HashSet<T> exclude)
		{
			if (exclude == null || exclude.Count == 0) return totalWeight;

			double availableWeight = 0;
			foreach (var pair in Weights)
			{
				if (!exclude.Contains(pair.Key))
				{
					availableWeight += pair.Value;
				}
			}

			if (availableWeight <= 0)
				throw new ArgumentException("Available weight must be greater than zero");

			return availableWeight;
		}

		private bool Contains(T item, IEnumerable<T> collection)
		{
			if (collection == null) return false;

			foreach (var i in collection)
			{
				if (EqualityComparer<T>.Default.Equals(i, item)) return true;
			}

			return false;
		}

		private double GetAllowedWeight(IEnumerable<T> allowed)
		{
			if (allowed == null)
				throw new ArgumentException("Allowed collection must not be null");

			double availableWeight = 0;
			foreach (var pair in Weights)
			{
				if (Contains(pair.Key, allowed))
				{
					availableWeight += pair.Value;
				}
			}

			if (availableWeight <= 0)
				throw new ArgumentException("Allowed weight must be greater than zero");

			return availableWeight;
		}
	}
}
