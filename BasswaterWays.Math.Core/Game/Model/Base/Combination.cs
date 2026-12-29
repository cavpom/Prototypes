namespace Assets.Scripts.Model.Base
{
    public class Combination
    {
        public readonly string Name;
        public int Index;
        public readonly Symbol Symbol;
        public readonly int Quantity;
        public bool Wildable { get; }

        public double Probability { get; private set; }
        public double ExpectedWays { get; private set; }
        public double Payout => ExpectedWays * Multiplier;
        public double Multiplier;

        public Combination(string name, Symbol symbol, int quantity, Symbol wild, double multiplier)
        {
            Name = name;
            Symbol = symbol;
            Quantity = quantity;
            Wildable = wild != null;
            Multiplier = multiplier;
        }

        internal void SetStatistics(double probability, double expectedWays)
        {
            Probability = probability;
            ExpectedWays = expectedWays;
        }
    }
}
