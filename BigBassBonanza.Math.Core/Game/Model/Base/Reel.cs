using Assets.Scripts.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public class Reel
    {
        public int Index;

        public Dictionary<Symbol, int> config = new Dictionary<Symbol, int>();
        private double[] probabilities;
        private Dictionary<Symbol, double[]> visibleCountProbabilities = new Dictionary<Symbol, double[]>();

        public List<Symbol> allowedSymbols;

		public Dictionary<Symbol, int[]> SymbolGroupLength = new Dictionary<Symbol, int[]>();
		public bool IsSequenceDirty { get; private set; } = true;

		public Symbol[] sequence;
        private Cell[] cells;

        private IRandom random;

		public Reel(int index, IRandom random)
        {
            Index = index;
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public void SetConfig(Dictionary<Symbol, int> config)
        {
            this.config = new Dictionary<Symbol, int>(config);
            if (allowedSymbols != null)
            {
                HashSet<Symbol> allowedSet = new HashSet<Symbol>(allowedSymbols);
                foreach (var symbol in this.config.Keys.ToArray())
                {
                    if (!allowedSet.Contains(symbol))
                    {
                        this.config.Remove(symbol);
                    }
                }
            }
            Recalculate();
			IsSequenceDirty = true;
        }

		public void SetReelGroupsConfig(Dictionary<Symbol, int[]> groupLength)
		{
			SymbolGroupLength = groupLength.ToDictionary(item => item.Key, item => item.Value.ToArray());
			IsSequenceDirty = true;
		}

		public void SetSymbolGroupLength(Symbol symbol, int[] groupLength)
		{
			if (symbol == null) throw new ArgumentNullException(nameof(symbol));
			if (groupLength == null) throw new ArgumentNullException(nameof(groupLength));
			if (SymbolGroupLength.TryGetValue(symbol, out int[] current) && current.SequenceEqual(groupLength)) return;

			SymbolGroupLength[symbol] = groupLength.ToArray();
			IsSequenceDirty = true;
		}

		public void Recalculate()
        {
            int maxIndex = 0;
            int sum = 0;
            foreach (var item in config)
            {
                sum += item.Value;
                if (item.Key.Index > maxIndex) maxIndex = item.Key.Index;
            }

            if (sum <= 0)
            {
                throw new System.Exception($"Reel {Index} symbols sum must be greater than zero.");
            }

            probabilities = new double[maxIndex + 1];
            foreach (var item in config)
            {
                probabilities[item.Key.Index] = (double)item.Value / sum;
            }
        }

        public double GetProbability(Symbol symbol)
        {
            return symbol.Index < probabilities.Length ? probabilities[symbol.Index] : 0.0;
        }

        public double GetVisibleCountProbability(Symbol symbol, int count)
        {
            if (symbol == null) return 0.0;
            if (!visibleCountProbabilities.TryGetValue(symbol, out double[] probabilities)) return 0.0;
            return count >= 0 && count < probabilities.Length ? probabilities[count] : 0.0;
        }

        public void RecalculateVisibleCountProbabilities()
        {
            visibleCountProbabilities.Clear();
            if (sequence == null || sequence.Length == 0 || cells == null || cells.Length == 0) return;

            foreach (var item in config)
            {
                Symbol symbol = item.Key;
                if (!symbol.IsScatter) continue;

                double[] counts = new double[cells.Length + 1];
                for (int stopIndex = 0; stopIndex < sequence.Length; stopIndex++)
                {
                    int visibleCount = 0;
                    for (int i = 0; i < cells.Length; i++)
                    {
                        if (sequence[(stopIndex + cells[i].y) % sequence.Length] == symbol)
                        {
                            visibleCount++;
                        }
                    }

                    counts[visibleCount]++;
                }

                for (int i = 0; i < counts.Length; i++)
                {
                    counts[i] /= sequence.Length;
                }

                visibleCountProbabilities[symbol] = counts;
            }
        }

        public void SetCells(IEnumerable<Cell> cells)
        {
            this.cells = cells.ToArray();
        }

        public void SetSequence(Symbol[] sequence)
        {
            this.sequence = sequence;
            RecalculateVisibleCountProbabilities();
			IsSequenceDirty = false;
        }

		public bool GenerateSequenceIfDirty()
		{
			if (!IsSequenceDirty) return false;

			this.GenerateReel();
			RecalculateVisibleCountProbabilities();
			IsSequenceDirty = false;
			return true;
		}

        public void Spin()
        {
            int stopIndex = random.NextInt(sequence.Length);
            foreach(var cell in cells)
            {
                cell.Symbol = sequence[(stopIndex + cell.y) % sequence.Length];
            }
        }

        /*public void GenetateReel()
        {
            int sum = 0;
            foreach (var item in config)
            {
                sum += item.Value;
            }
            List<Symbol> tempSequence = new List<Symbol>();
            foreach (var item in config)
            {
                for (int i = 0; i < item.Value; i++)
                {
                    tempSequence.Add(item.Key);
                }
            }
            tempSequence.Shuffle(Index + 1);
            sequence = tempSequence.ToArray();
        }*/
    }
}
