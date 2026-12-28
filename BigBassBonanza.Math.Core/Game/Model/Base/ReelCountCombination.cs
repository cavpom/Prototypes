namespace Assets.Scripts.Model.Base
{
	public class ReelCountCombination : Combination
	{
		public ReelCountCombination(string name, Symbol symbol, int quantity, double multiplier = 0)
			: base(name, symbol, quantity, null, multiplier) { }

		public virtual bool IsTriggers(ReelCountEleset eleset)
		{
			return eleset.Symbol == Symbol && eleset.TotalCount >= Quantity;
		}

		public virtual bool IsTriggers(int[] countsByReel)
		{
			int totalCount = 0;
			for (int i = 0; i < countsByReel.Length; i++)
			{
				totalCount += countsByReel[i];
			}

			return totalCount >= Quantity;
		}

		public override bool IsTriggers(Symbol[] symbols)
		{
			return false;
		}
	}

	public class AnticipationReelCountCombination : ReelCountCombination
	{
		public AnticipationReelCountCombination(string name, Symbol symbol, int quantity, double multiplier = 0)
			: base(name, symbol, quantity, multiplier) { }

		public override bool IsTriggers(ReelCountEleset eleset)
		{
			return eleset.Symbol == Symbol && IsTriggers(eleset.CountsByReel);
		}

		public override bool IsTriggers(int[] countsByReel)
		{
			int totalCount = 0;
			for (int i = 0; i < countsByReel.Length - 1; i++)
			{
				totalCount += countsByReel[i];
			}

			return totalCount >= Quantity;
		}
	}
}
