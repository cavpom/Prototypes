namespace Assets.Scripts.Model.Base
{
    public class ScatterLine : Line
    {
        public readonly Symbol Symbol;
        public ScatterLine(string name, Cell[] cells, Symbol symbol) : base(name, cells)
        {
            Symbol = symbol;
        }

        public override int GetElesetHash()
        {
            int count = 0;
            foreach (Cell cell in cells)
            {
                if (cell.Symbol == Symbol)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
