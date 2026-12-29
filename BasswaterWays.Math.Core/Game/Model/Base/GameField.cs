using Assets.Scripts.Utils;
using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public class GameField
    {
        public Cell[] cells;
        private Cell[,] cellsByCoordinates;
        private Cell[] cellsById;
        private Symbol empty;

        public int Width { get; private set; }
        public int Height { get; private set; }

        private IRandom random;

        public GameField(Cell[] cells, int width, int height, IRandom random)
        {
            this.random = random ?? throw new System.ArgumentNullException(nameof(random));
			this.cells = cells.ToArray();
            Width = width;
            Height = height;
            cellsByCoordinates = new Cell[Width, Height];
            cellsById = new Cell[cells.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                Cell cell = cells[i];
                cellsByCoordinates[cell.x, cell.y] = cell;
                cellsById[cell.id] = cell;
            }

            empty = Symbol.Empty;

        }

        public void Reset(bool hardReset = false)
        {
            if (hardReset)
            {
                foreach (var cell in cells)
                {
                    cell.Symbol = empty;
                }
            }
        }

        public Cell GetCell(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height) return cellsByCoordinates[x, y];

            Logger.Error($"Cell with coordinates x:{x} y:{y} not found");
            return null;
        }

        public Cell GetCell(int id)
        {
            if (id >= 0 && id < cellsById.Length) return cellsById[id];

            Logger.Error($"Cell with id {id} not found");
            return null;
        }

        public Cell GetRandomEmptyCell()
        {
            int emptyCells = 0;
            foreach (var cell in cells)
            {
                if (cell.Symbol.IsEmpty)
                {
                    emptyCells++;
                }
            }

            if (emptyCells == 0) return null;

            int index = random.NextInt(emptyCells);

            foreach (var cell in cells)
            {
                if (!cell.Symbol.IsEmpty) continue;

                if (index == 0) return cell;
                index--;
            }

            return null;
        }
    }
}
