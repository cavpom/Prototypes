using Assets.Scripts.Utils;
using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public class GameField
    {
        public Cell[] cells;
        private Cell[,] cellsByCoordinates;
        private Cell[] cellsById;
        private int[] cellIndecies;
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
            cellIndecies = new int[cells.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                cellIndecies[i] = i;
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

        public void PlaceScatter(int x, int y, Scatter scatter)
        {
            PlaceScatter(GetCell(x, y), scatter);
        }

        public void PlaceScatter(Cell cell, Scatter scatter)
        {
            if (cell != null && scatter != null)
            {
                cell.Symbol = scatter;
            }
        }

        public int GetScattersCount()
        {
            int count = 0;
            foreach (var cell in cells)
            {
                if (cell.Symbol is Scatter)
                {
                    count++;
                }
            }

            return count;
        }

        public int GetScattersCountByType<T>()
        {
            int count = 0;
            foreach (var cell in cells)
            {
                if (cell.Symbol is T)
                {
                    count++;
                }
            }

            return count;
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
