namespace Assets.Scripts.Model.Base
{
    public readonly struct WayWin
    {
        public readonly Combination Combination;
        public readonly int ActualQuantity;
        public readonly int Ways;
        public readonly double Multiplier;
        public readonly ulong WinningCellsMask;

        public double Win => Ways * Multiplier;

        public WayWin(Combination combination, int actualQuantity, int ways, ulong winningCellsMask)
        {
            Combination = combination;
            ActualQuantity = actualQuantity;
            Ways = ways;
            Multiplier = combination.Multiplier;
            WinningCellsMask = winningCellsMask;
        }
    }
}
