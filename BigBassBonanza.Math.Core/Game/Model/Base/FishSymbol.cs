namespace Assets.Scripts.Model.Base
{
    public class FishSymbol : Symbol
    {
        // Fish prize in multiples of the total bet; independent of line payouts.
        public double Prize;

        // Display only. The unpriced reel symbol also uses the first image.
        public int Level => Prize >= 50 ? 4 : Prize >= 25 ? 3 : Prize >= 15 ? 2 : 1;

        public FishSymbol(string id = "E", ushort index = 0, double prize = 0) : base(id, index)
        {
            Prize = prize;
        }
    }
}
