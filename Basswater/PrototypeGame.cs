using Assets.Scripts.Constructor;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Simulator.Executors;
using Assets.Scripts.Simulator.Stats;

namespace BigBassBonanza.BlazorPrototype;

public sealed class PrototypeGame
{
    public const decimal Stake = 1m;
    private const decimal StartingBalance = 1000m;
    private readonly BigBassSlotModule module;
    private readonly BigBassBaseExecutor executor;

    public PrototypeGame()
    {
        var constructor = new ModulesConstructor();
        constructor.Construct();
        module = constructor.MainModule.FindFirstOfType<BigBassSlotModule>();
        executor = new BigBassBaseExecutor(module, new BaseRoundInfo(module.lines.collection.Length));
        Paytable = module.combinations.lineCombinationsCollection
            .GroupBy(combination => combination.Symbol)
            .OrderBy(group => group.Key.Index)
            .Select(group => new PaytableRow(group.Key.Id, ImageKey(group.Key),
                group.ToDictionary(combination => combination.Quantity, combination => combination.Multiplier)))
            .ToArray();
        PaytableLengths = Paytable.SelectMany(row => row.Pays.Keys).Distinct().OrderBy(length => length).ToArray();
    }

    public int Width => module.gameField.Width;
    public int Height => module.gameField.Height;
    public IReadOnlyList<PaytableRow> Paytable { get; }
    public IReadOnlyList<int> PaytableLengths { get; }
    public long Spins { get; private set; }
    public decimal TotalWin { get; private set; }
    public decimal Balance => StartingBalance + TotalWin - Spins * Stake;
    public decimal? SessionRtp => Spins > 0 ? TotalWin / (Spins * Stake) : null;
    public bool CanSpin => Balance >= Stake;

    public SpinResult Preview()
    {
        module.reels.Spin();
        return Snapshot();
    }

    public SpinResult Spin()
    {
        if (!CanSpin) throw new InvalidOperationException("The demo balance is too low.");
        executor.PrepareSpin();
        executor.Spin();
        Spins++;
        TotalWin += (decimal)executor.roundInfo.Winning * Stake;
        return Snapshot();
    }

    private static string ImageKey(Symbol symbol) => symbol switch
    {
        FishSymbol fish => $"e-{fish.Level}",
        { Id: "A" } => "bobber-ripples",
        _ => symbol.Id.ToLowerInvariant()
    };

    private SpinResult Snapshot()
    {
        var round = executor.roundInfo;
        var symbols = module.gameField.cells.Select(cell =>
        {
            Symbol symbol = cell.Symbol;
            double? prize = symbol is FishSymbol { Prize: > 0 } fish ? fish.Prize : null;
            return new ReelSymbol(symbol.Id, ImageKey(symbol), prize);
        }).ToArray();

        var lines = module.lines.collection.Select((line, index) =>
        {
            Combination? win = round.WinCombinations[index];
            return new PaylineResult(line.Name, line.cells.Select(cell => cell.id).ToArray(),
                win?.Name, win?.Quantity ?? 0, win?.Multiplier ?? 0);
        }).ToArray();

        return new SpinResult(symbols, lines, round.Winning, round.TriggeredScatterCombination?.Name);
    }
}

public sealed record ReelSymbol(string Id, string Image, double? Prize);
public sealed record PaylineResult(string Number, int[] Cells, string? Combination, int MatchLength, double Win);
public sealed record SpinResult(ReelSymbol[] Symbols, PaylineResult[] Lines, double Win, string? Bonus);
public sealed record PaytableRow(string SymbolId, string Image, IReadOnlyDictionary<int, double> Pays);
