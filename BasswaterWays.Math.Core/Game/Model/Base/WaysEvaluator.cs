using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Scripts.Model.Base
{
    public sealed class WaysEvaluator
    {
        private readonly WaysContext context;
        private readonly (int SymbolIndex, bool Wildable, Combination[] ByLength)[] paytable;
        private readonly WayWin[] wins;

        public WaysEvaluator(int reelCount, IEnumerable<Combination> combinations)
        {
            if (reelCount < 1) throw new ArgumentOutOfRangeException(nameof(reelCount));
            paytable = combinations
                .Where(c => !c.Symbol.IsWild && !c.Symbol.IsMarker && !c.Symbol.IsEmpty)
                .GroupBy(c => (int)c.Symbol.Index)
                .OrderBy(group => group.Key)
                .Select(group =>
                {
                    var byLength = new Combination[reelCount + 1];
                    bool wildable = group.First().Wildable;
                    foreach (Combination combination in group)
                    {
                        int length = combination.Quantity;
                        if (length < 1 || length > reelCount || byLength[length] != null)
                            throw new ArgumentException($"Invalid or duplicate ways combination: {combination.Name}.", nameof(combinations));
                        if (combination.Wildable != wildable)
                            throw new ArgumentException($"All pay lengths for a symbol must agree on wild substitution: {combination.Name}.", nameof(combinations));
                        byLength[length] = combination;
                    }
                    return (group.Key, wildable, byLength);
                })
                .ToArray();
            int symbolCount = paytable.Length == 0 ? 0 : paytable[paytable.Length - 1].SymbolIndex + 1;
            context = new WaysContext(symbolCount, reelCount);
            wins = new WayWin[paytable.Length];
        }

        // Results are valid until the next evaluation on this instance.
        public ReadOnlySpan<WayWin> Evaluate(GameField field)
        {
            context.Generate(field);
            int winCount = 0;
            foreach (var entry in paytable)
            {
                int length = 0;
                int ways = 1;
                ulong cells = 0;
                for (int reel = 0; reel < context.ReelsCount; reel++)
                {
                    int naturalCount = context.GetCount(entry.SymbolIndex, reel);
                    int wildCount = entry.Wildable ? context.GetWildCount(reel) : 0;
                    int count = naturalCount + wildCount;
                    if (count == 0) break;

                    length++;
                    ways = checked(ways * count);
                    cells |= context.GetCellMask(entry.SymbolIndex, reel);
                    if (wildCount > 0) cells |= context.GetWildCellMask(reel);
                }

                Combination combination = entry.ByLength[length];
                if (combination != null && combination.Multiplier > 0)
                    wins[winCount++] = new WayWin(combination, length, ways, cells);
            }
            return wins.AsSpan(0, winCount);
        }
    }
}
