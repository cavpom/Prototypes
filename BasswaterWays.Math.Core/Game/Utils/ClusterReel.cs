using Assets.Scripts.Model.Base;
using System;
using System.Collections.Generic;

namespace Assets.Scripts.Utils
{
	public class ClusterReel
	{
		public List<Cluster> clusters = new List<Cluster>();
		public int Count => clusters.Count;

		public bool TryInsertCluster(Cluster cluster, int avoidRange, IRandom random)
		{
			List<int> indexies = new List<int>();
			for (int i = 0; i <= Count; i++)
			{
				if (Check(cluster.Symbol, i, avoidRange)) indexies.Add(i);
			}
			if (indexies.Count != 0)
			{
				clusters.Insert(indexies[random.NextInt(indexies.Count)], cluster);
				return true;
			}
			else
			{
				clusters.Insert(random.NextInt(clusters.Count), cluster);
				return false;
			}
		}

		private bool Check(Symbol symbol, int index, int avoidRange)
		{
			if (Count == 0) return true;

			int left = index - 1;
			int right = index;

			int range = avoidRange;

			// Проверка влево
			while (range > 0)
			{
				if (left < 0) left = Count - 1;
				if (clusters[left].Symbol == symbol) return false;
				range -= clusters[left].Count;
				left--;
			}

			range = avoidRange;
			// Проверка вправо
			while (range > 0)
			{
				if (right == Count) right = 0;
				if (clusters[right].Symbol == symbol) return false;
				range -= clusters[right].Count;
				right++;
			}

			return true;
		}

		public Symbol[] ExportSequence()
		{
			List<Symbol> sequence = new List<Symbol>();
			foreach(var cluster in clusters)
			{
				for (int i = 0; i < cluster.Count; i++)
				{
					sequence.Add(cluster.Symbol);
				}
			}
			return sequence.ToArray();
		}

		public override string ToString()
		{
			return string.Join(",", clusters.ConvertAll<Symbol>(x => x.Symbol));
		}
	}

	public class Cluster
	{
		public Symbol Symbol;
		public int Count;

		public Cluster(Symbol symbol, int count)
		{
			Symbol = symbol;
			Count = count;
		}

		public override string ToString()
		{
			return $"{Symbol.Id}x{Count}";
		}
	}
}
