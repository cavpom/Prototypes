namespace Assets.Scripts.Model.Base
{
    public sealed class MarkerSymbol : Symbol
    {
        public const string SymbolId = "O";
        public ColorMask Color { get; }

        public MarkerSymbol(ColorMask color, ushort index) : base(SymbolId, index)
        {
            Color = color;
        }
    }
}
