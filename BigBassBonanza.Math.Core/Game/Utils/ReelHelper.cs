using Assets.Scripts.Model.Base;
using System.Collections.Generic;

namespace Assets.Scripts.Utils
{
	public static class ReelHelper
	{
		public static void GenerateReel(this Reel reel)
		{
			IRandom random = RandomManager.Get(reel.Index + 1);
			var clusters = new List<Cluster>();

			// Генерируем кластеры
			foreach (var kvp in reel.config)
			{
				var symbol = kvp.Key;
				var left = kvp.Value;

				while (left > 0)
				{
					int clusterLength = GenerateCluster(symbol, left);
					clusters.Add(new Cluster(symbol, clusterLength));
					left -= clusterLength;
				}
			}

			// Перемешиваем порядок вставки
			clusters.Shuffle(random);

			// Используем ClusterReel для безопасной вставки
			ClusterReel clusterReel = new ClusterReel();
			int avoidRange = 1;  // Минимум 1 символ между одинаковыми

			foreach (var cluster in clusters)
			{
				bool inserted = clusterReel.TryInsertCluster(cluster, avoidRange, random);

			}

			// Экспортируем sequence
			reel.sequence = clusterReel.ExportSequence();

			int GenerateCluster(Symbol symbol, int maxCount = int.MaxValue)
			{
				if (!reel.SymbolGroupLength.TryGetValue(symbol, out int[] weights))
				{
					return maxCount;
				}

				int totalWeight = 0;
				for (int length = 1; length <= weights.Length && length <= maxCount; length++)
				{
					if (!CanBuildRemainder(maxCount - length, weights)) continue;
					totalWeight += weights[length - 1];
				}

				if (totalWeight == 0) return maxCount;

				double rngValue = random.NextDouble() * totalWeight;
				int cumulative = 0;

				for (int length = 1; length <= weights.Length && length <= maxCount; length++)
				{
					if (!CanBuildRemainder(maxCount - length, weights)) continue;
					cumulative += weights[length - 1];
					if (rngValue < cumulative)
					{
						return length;
					}
				}

				return maxCount;
			}

			bool CanBuildRemainder(int count, int[] weights)
			{
				if (count == 0) return true;
				if (count < 0) return false;

				bool[] reachable = new bool[count + 1];
				reachable[0] = true;

				for (int current = 0; current <= count; current++)
				{
					if (!reachable[current]) continue;

					for (int length = 1; length <= weights.Length; length++)
					{
						if (weights[length - 1] <= 0) continue;

						int next = current + length;
						if (next <= count)
						{
							reachable[next] = true;
						}
					}
				}

				return reachable[count];
			}
		}

		public static List<Cluster> ShuffleClusters(List<Cluster> clusters, IRandom random)
		{
			List<Cluster> result = new List<Cluster>();
			clusters.Shuffle(random);

			foreach (var cluster in clusters)
			{
				if (result.Count == 0)
				{
					result.Add(cluster);
					continue;
				}

				int index = result.FindLastIndex(x => x.Symbol != cluster.Symbol);
				result.Insert(index + 1, cluster);
			}

			return result;
		}
	}
}
