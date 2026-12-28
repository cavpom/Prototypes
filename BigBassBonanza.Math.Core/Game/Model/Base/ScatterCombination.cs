namespace Assets.Scripts.Model.Base
{
    public class ScatterCombination : Combination
    {
        public ScatterCombination(string name, Symbol symbol, int quantity)
            : base(name, symbol, quantity, null, 0) { }

        public virtual bool IsTriggers(int scatterCount) => scatterCount >= Quantity;

        public override bool IsTriggers(Symbol[] symbols) => false;
        public override bool IsWildlessTriggers(Symbol[] symbols) => false;
    }
}
