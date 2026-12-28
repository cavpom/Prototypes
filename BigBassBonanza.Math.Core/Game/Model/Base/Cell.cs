namespace Assets.Scripts.Model.Base
{
    public class Cell
    {
        public readonly int id;
        public readonly int x;
        public readonly int y;
        public Symbol Symbol;

        public Cell(int id, int x, int y)
        {
            this.id = id;
            this.x = x;
            this.y = y;
        }
    }
}
