using System;

namespace Assets.Scripts.Model.Base
{
    internal sealed class WaysContext
    {
        private readonly int[,] counts;
        private readonly ulong[,] cellMasks;
        private readonly int wildIndex;

        public int ReelsCount => counts.GetLength(1);

        public WaysContext(int symbolCount, int reelsCount)
        {
            wildIndex = symbolCount;
            counts = new int[symbolCount + 1, reelsCount];
            cellMasks = new ulong[symbolCount + 1, reelsCount];
        }

        public void Generate(GameField field)
        {
            if (field.Width != ReelsCount || field.cells.Length > 64)
                throw new ArgumentException("Field must match the reel count and fit in a 64-cell mask.", nameof(field));

            Array.Clear(counts, 0, counts.Length);
            Array.Clear(cellMasks, 0, cellMasks.Length);
            foreach (Cell cell in field.cells)
            {
                Symbol symbol = cell.Symbol;
                if (symbol == null || symbol.IsEmpty || symbol.IsMarker) continue;
                if (symbol.IsWild && cell.x == 0) continue;
                if (!symbol.IsWild && symbol.Index >= wildIndex) continue;

                int index = symbol.IsWild ? wildIndex : symbol.Index;
                counts[index, cell.x]++;
                cellMasks[index, cell.x] |= 1UL << cell.id;
            }
        }

        public int GetCount(int symbolIndex, int reel) => counts[symbolIndex, reel];
        public ulong GetCellMask(int symbolIndex, int reel) => cellMasks[symbolIndex, reel];
        public int GetWildCount(int reel) => counts[wildIndex, reel];
        public ulong GetWildCellMask(int reel) => cellMasks[wildIndex, reel];
    }
}
