using System;
using Assets.Scripts.Model.Base;

namespace Assets.Scripts.Simulator.Executors
{
    public sealed class BigBassFullExecutor
    {
        public BigBassBaseExecutor BaseExecutor { get; }
        public BigBassFreeSpinsExecutor FreeSpinsExecutor { get; }

        public ColorMask TriggeredBonusMask => BaseExecutor.roundInfo.TriggeredBonusMask;
        public bool IsBonusActive => TriggeredBonusMask != ColorMask.None && !FreeSpinsExecutor.IsFinished;
        public double BaseWin => BaseExecutor.roundInfo.Winning;
        public double BonusWin => TriggeredBonusMask == ColorMask.None ? 0 : FreeSpinsExecutor.TotalWin;
        public double TotalWin => BaseWin + BonusWin;

        public BigBassFullExecutor(BigBassBaseExecutor baseExecutor, BigBassFreeSpinsExecutor freeSpinsExecutor)
        {
            BaseExecutor = baseExecutor;
            FreeSpinsExecutor = freeSpinsExecutor;
        }

        public void StartRound()
        {
            if (IsBonusActive) throw new InvalidOperationException("The current bonus must finish first.");

            BaseExecutor.PrepareSpin();
            BaseExecutor.Spin();
            if (TriggeredBonusMask != ColorMask.None)
                FreeSpinsExecutor.Start();
        }

        public FreeSpinsSpinResult StepBonus()
        {
            if (!IsBonusActive) throw new InvalidOperationException("There is no active bonus.");
            return FreeSpinsExecutor.Step();
        }

        public void Spin()
        {
            StartRound();
            while (IsBonusActive)
                StepBonus();
        }
    }
}
