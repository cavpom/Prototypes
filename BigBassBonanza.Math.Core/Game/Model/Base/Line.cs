using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public class Line
    {
        public string Name;
        public Cell[] cells;
        public Line(string name, Cell[] cells)
        {
            this.Name = name;
            this.cells = cells;
        }

        public virtual int GetElesetHash()
        {
            return Eleset.ComputeHash(cells);
        }

		public override string ToString()
		{
			return cells.ToList().ConvertAll(c => c.Symbol?.Id ?? "null").Stringify();
		}
    }
}
