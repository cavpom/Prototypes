namespace Assets.Scripts.Model.Base
{
    public class Eleset
    {
        private const int SymbolHashBits = 6;
        private const int MaxSymbolsInIntHash = 32 / SymbolHashBits;
        private const int SymbolHashMask = (1 << SymbolHashBits) - 1;

        public int Hash;

        public Symbol[] Symbols;
        public Combination Combination;
		public Combination WildlessCombination;
		protected int scattersCount;
        public int ScattersCount => scattersCount;
		private bool hasWild;
		public bool HasWild => hasWild;

		public bool UsesWild => HasWild && Combination != WildlessCombination;
        public bool HasWildlessWin => WildlessCombination != null;

        public double BaseProbability;
        public double ConditionalProbability = 1;
        public double Probability => BaseProbability * ConditionalProbability;

        public Eleset(Symbol[] symbols)
        {
            Symbols = symbols;

            if (symbols != null)
            {
                foreach (var symbol in symbols)
                {
                    if (symbol.IsScatter)
                    {
                        scattersCount++;
                    }
                    else if (symbol.IsWild)
                    {
                        hasWild = true;
                    }
                }
            }

            Hash = GetHash();
        }

        protected virtual int GetHash()
        {
            return ComputeHash(Symbols);
        }

        public static int ComputeHash(Symbol[] symbols)
        {
            int hash = 0;
            int count = symbols.Length > MaxSymbolsInIntHash ? MaxSymbolsInIntHash : symbols.Length;
            for (int i = 0; i < count; i++)
            {
                hash |= (symbols[i].Index & SymbolHashMask) << (i * SymbolHashBits);
            }

            return hash;
        }

        public static int ComputeHash(Cell[] cells)
        {
            int hash = 0;
            int count = cells.Length > MaxSymbolsInIntHash ? MaxSymbolsInIntHash : cells.Length;
            for (int i = 0; i < count; i++)
            {
                hash |= (cells[i].Symbol.Index & SymbolHashMask) << (i * SymbolHashBits);
            }

            return hash;
        }

        public override string ToString()
        {
            return Symbols.Stringify("");
        }
    }
}
