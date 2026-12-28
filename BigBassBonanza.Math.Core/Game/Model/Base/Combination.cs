using System.Collections.Generic;
using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public class Combination
    {
        public readonly string Name;
        public int Index;
        public readonly Symbol Symbol;
        public readonly int Quantity;
        private Symbol Wild;
        public bool Wildable => Wild != null;

        public List<Eleset> elesets = new List<Eleset>();
        protected double probability;
        public double Probability => probability;
        public double Payout => probability * Multiplier;
        public double BetPerLinePayout => Payout * BetPerLineMultiplier;

        public double Multiplier;
        public double BetPerLineMultiplier;

        public Combination(string name, Symbol symbol, int quantity, Symbol wild, double multiplier)
        {
            Name = name;
            Symbol = symbol;
            Quantity = quantity;
            Wild = wild;
            Multiplier = multiplier;
        }

        public void SetBetPerLineMultiplier(double betPerLineMultiplier)
		{
			BetPerLineMultiplier = betPerLineMultiplier;
		}

		public void Recalculate()
        {
            probability = 0;
            foreach (Eleset eleset in elesets)
            {
                probability += eleset.Probability;
            }
        }

        public void AddEleset(Eleset eleset)
        {
            elesets.Add(eleset);
        }

        public virtual bool IsTriggers(Symbol[] symbols)
        {
            for (int i = 0; i < Quantity; i++)
            {
                if (symbols[i].Index == Symbol.Index || (Wild != null && symbols[i].Index == Wild.Index)) continue;
                return false;
            }
            return true;
        }

		public virtual bool IsWildlessTriggers(Symbol[] symbols)
		{
			for (int i = 0; i < Quantity; i++)
			{
				if (symbols[i].Index == Symbol.Index) continue;
				return false;
			}
			return true;
		}
	}
}
