using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public class Lines
    {
        public Line[] collection;
		public ScatterLine scatterLine;
		public Lines(Line[] lines, ScatterLine scatterLine)
        {
            collection = lines.ToArray();
            this.scatterLine = scatterLine;
		}

        public Line GetLine(string name)
        {
            foreach (var line in collection)
            {
                if (line.Name == name) return line;
            }
            return null;
        }

        public Line GetScatterLine()
        {
            return scatterLine;

		}
    }
}
