using System;
using System.Linq;

namespace Assets.Scripts.Model.Base
{
	public class ReelCountEleset : Eleset
	{
		private const int SymbolHashBits = 6;
		private const int CountHashBits = 4;
		private const int CountHashMask = (1 << CountHashBits) - 1;
		private const int HashMarker = 1 << 30;

		public Symbol Symbol { get; private set; }
		public int[] CountsByReel { get; private set; }
		public int TotalCount { get; private set; }

		public ReelCountEleset(Symbol symbol, int[] countsByReel) : base(null)
		{
			Symbol = symbol ?? throw new ArgumentNullException(nameof(symbol));
			CountsByReel = countsByReel.ToArray();
			TotalCount = CountsByReel.Sum();
			Hash = GetHash();
		}

		protected override int GetHash()
		{
			if (Symbol == null || CountsByReel == null) return 0;

			int hash = HashMarker | (Symbol.Index & ((1 << SymbolHashBits) - 1));
			int count = CountsByReel.Length;
			for (int i = 0; i < count; i++)
			{
				hash |= (CountsByReel[i] & CountHashMask) << (SymbolHashBits + i * CountHashBits);
			}

			return hash;
		}

		public override string ToString()
		{
			return $"{Symbol.Id}x{TotalCount}[{string.Join("", CountsByReel)}]";
		}
	}
}
