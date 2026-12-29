using Assets.Scripts.Configs.FreeSpins;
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
    private readonly BigBassFullExecutor executor;

    public PrototypeGame()
    {
        var constructor = new ModulesConstructor();
        constructor.Construct();
        var mainModule = constructor.MainModule;
        module = mainModule.FindFirstOfType<BigBassSlotModule>();
        var baseExecutor = new BigBassBaseExecutor(module, new BaseRoundInfo(module.gameField.Height));
        var bonusModule = new BigBassFreeSpinsConstructor(new FreeSpinsTestConfig(), mainModule.Random).module;
        var bonusExecutor = new BigBassFreeSpinsExecutor(bonusModule, mainModule.Random);
        executor = new BigBassFullExecutor(baseExecutor, bonusExecutor);
        Paytable = module.combinations.waysCombinationsCollection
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
    public bool BonusActive => executor.IsBonusActive;
    public int BonusTier => executor.FreeSpinsExecutor.TierNumber;
    public int FreeSpinsLeft => executor.FreeSpinsExecutor.RemainingSpins;
    public int FisherProgress => executor.FreeSpinsExecutor.FisherProgress;
    public int FishersPerUpgrade => BigBassFreeSpinsExecutor.FishersPerUpgrade;
    public IReadOnlyList<int> CollectMultipliers => executor.FreeSpinsExecutor.Module.CollectMultipliersByTier;
    public double BonusWin => executor.BonusWin;

    public SpinResult Preview()
    {
        module.reels.Spin();
        return SnapshotBase();
    }

    public SpinResult Spin()
    {
        if (!CanSpin) throw new InvalidOperationException("The demo balance is too low.");
        executor.StartRound();
        Spins++;
        TotalWin += (decimal)executor.BaseWin * Stake;
        return SnapshotBase();
    }

    public SpinResult StepBonus()
    {
        var spin = executor.StepBonus();
        TotalWin += (decimal)spin.Win * Stake;
        return Snapshot(executor.FreeSpinsExecutor.Module.gameField, executor.FreeSpinsExecutor.LastWayWins,
            spin.Win, spin.FishTotal * spin.CollectMultiplier);
    }

    private static string ImageKey(Symbol symbol) => symbol switch
    {
        FishSymbol fish => $"e-{fish.Level}",
        MarkerSymbol { Color: not ColorMask.None } marker => $"marker-{marker.Color.ToString().ToLowerInvariant()}",
        { Id: "A" } => "bobber-ripples",
        _ => symbol.Id.ToLowerInvariant()
    };

    private SpinResult SnapshotBase()
    {
        var round = executor.BaseExecutor.roundInfo;
        return Snapshot(module.gameField, round.WayWins, round.Winning);
    }

    private SpinResult Snapshot(GameField field, ReadOnlySpan<WayWin> wins, double win, double? fisherPrize = null)
    {
        var symbols = field.cells.Select(cell =>
        {
            Symbol symbol = cell.Symbol;
            double? prize = symbol is FishSymbol { Prize: > 0 } fish ? fish.Prize : null;
            if (symbol.IsWild) prize = fisherPrize;
            ColorMask color = symbol is MarkerSymbol marker ? marker.Color : ColorMask.None;
            return new ReelSymbol(symbol.Id, ImageKey(symbol), prize, color);
        }).ToArray();

        var wayWins = new WaysWinResult[wins.Length];
        for (int i = 0; i < wayWins.Length; i++)
        {
            WayWin way = wins[i];
            wayWins[i] = new WaysWinResult(way.Combination.Symbol.Id, way.ActualQuantity, way.Ways, way.Win, way.WinningCellsMask);
        }

        string? bonus = executor.TriggeredBonusMask == ColorMask.None ? null : executor.TriggeredBonusMask.ToString();
        return new SpinResult(symbols, wayWins, win, bonus, fisherPrize.HasValue);
    }
}

public sealed record ReelSymbol(string Id, string Image, double? Prize, ColorMask MarkerColor);
public sealed record WaysWinResult(string SymbolId, int Reels, int Ways, double Win, ulong Cells);
public sealed record SpinResult(ReelSymbol[] Symbols, WaysWinResult[] WayWins, double Win, string? Bonus, bool IsFreeSpin);
public sealed record PaytableRow(string SymbolId, string Image, IReadOnlyDictionary<int, double> Pays);
