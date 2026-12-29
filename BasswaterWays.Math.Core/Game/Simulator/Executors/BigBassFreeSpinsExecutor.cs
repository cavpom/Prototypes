using System;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Simulator.Executors
{
    public sealed class BigBassFreeSpinsExecutor
    {
        public const int FishersPerUpgrade = 4;
        private readonly IRandom random;
        private readonly WaysEvaluator waysEvaluator;
        private readonly Symbol fisher;
        private readonly int[] fisherReels = { 1, 2, 3, 4 };
        private readonly WayWin[] lastWayWins = new WayWin[3];
        private int lastWayWinCount;
        private int tierIndex;

        public BigBassFreeSpinsModule Module { get; }
        public int TierNumber => tierIndex + 1;
        public int RemainingSpins { get; private set; }
        public int TierFisherBudget { get; private set; }
        public int RemainingFishers => Module.fisherScheduler.RemainingFishers;
        public int FishersLanded { get; private set; }
        public int FisherProgress => Math.Min(FishersLanded, (Module.CollectMultipliersByTier.Length - 1) * FishersPerUpgrade);
        public double TotalWin { get; private set; }
        public bool IsFinished { get; private set; } = true;
        public ReadOnlySpan<WayWin> LastWayWins => lastWayWins.AsSpan(0, lastWayWinCount);

        public BigBassFreeSpinsExecutor(BigBassFreeSpinsModule module, IRandom random)
        {
            Module = module ?? throw new ArgumentNullException(nameof(module));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            if (module.gameField.Width != 5 || module.gameField.Height != 3)
                throw new ArgumentException("This free-spins executor expects a 5×3 field.", nameof(module));
            waysEvaluator = new WaysEvaluator(module.gameField.Width, module.combinations.waysCombinationsCollection);
            fisher = module.symbols.Get("W");
        }

        public void Start()
        {
            FishersLanded = 0;
            TotalWin = 0;
            lastWayWinCount = 0;
            for (int i = 0; i < fisherReels.Length; i++) fisherReels[i] = i + 1;
            Module.gameField.Reset(true);
            StartTier(0);
            IsFinished = false;
        }

        public FreeSpinsSpinResult Step()
        {
            if (IsFinished) throw new InvalidOperationException("Start a free-spins round before stepping.");

            int playedTier = TierNumber;
            int multiplier = Module.CollectMultipliersByTier[tierIndex];
            int fishers = Module.fisherScheduler.TakeForSpin(RemainingSpins);

            Module.reels.ShuffleReelSequences();
            Module.reels.Spin();
            PlaceFishers(fishers);
            double fishTotal = AssignFishPrizes(fishers);

            var ways = waysEvaluator.Evaluate(Module.gameField);
            ways.CopyTo(lastWayWins);
            lastWayWinCount = ways.Length;
            double waysWin = 0;
            foreach (WayWin win in ways) waysWin += win.Win;
            double collectWin = fishTotal * fishers * multiplier;
            TotalWin += waysWin + collectWin;

            FishersLanded += fishers;
            RemainingSpins--;
            var result = new FreeSpinsSpinResult(playedTier, RemainingSpins, fishers, FisherProgress,
                multiplier, fishTotal, waysWin, collectWin);

            if (RemainingSpins == 0)
            {
                bool hasNextTier = tierIndex + 1 < Module.CollectMultipliersByTier.Length;
                if (hasNextTier && FishersLanded >= playedTier * FishersPerUpgrade)
                    StartTier(tierIndex + 1);
                else
                    IsFinished = true;
            }
            return result;
        }

        private void StartTier(int index)
        {
            tierIndex = index;
            RemainingSpins = Module.FreeSpinsPerTier;
            TierFisherBudget = Module.fisherScheduler.StartTier(index);
        }

        private void PlaceFishers(int count)
        {
            for (int i = 0; i < count; i++)
            {
                int chosen = random.NextInt(i, fisherReels.Length);
                int reel = fisherReels[chosen];
                fisherReels[chosen] = fisherReels[i];
                fisherReels[i] = reel;
                Module.gameField.GetCell(reel, random.NextInt(Module.gameField.Height)).Symbol = fisher;
            }
        }

        private double AssignFishPrizes(int fishers)
        {
            var factory = fishers > 0 ? Module.fishWithFisher : Module.fishWithoutFisher;
            double total = 0;
            foreach (Cell cell in Module.gameField.cells)
            {
                if (!(cell.Symbol is FishSymbol)) continue;
                FishSymbol priced = factory.GetFishSymbol();
                cell.Symbol = priced;
                total += priced.Prize;
            }
            return total;
        }
    }

    public readonly struct FreeSpinsSpinResult
    {
        public int TierNumber { get; }
        public int SpinsLeftInTier { get; }
        public int Fishers { get; }
        public int FisherProgress { get; }
        public int CollectMultiplier { get; }
        public double FishTotal { get; }
        public double WaysWin { get; }
        public double CollectWin { get; }
        public double Win => WaysWin + CollectWin;

        public FreeSpinsSpinResult(int tierNumber, int spinsLeftInTier, int fishers, int fisherProgress,
            int collectMultiplier, double fishTotal, double waysWin, double collectWin)
        {
            TierNumber = tierNumber;
            SpinsLeftInTier = spinsLeftInTier;
            Fishers = fishers;
            FisherProgress = fisherProgress;
            CollectMultiplier = collectMultiplier;
            FishTotal = fishTotal;
            WaysWin = waysWin;
            CollectWin = collectWin;
        }
    }
}
