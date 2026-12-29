using System;
using Assets.Scripts.Model.Base;

namespace Assets.Scripts.Simulator.Stats
{
    public class BaseRoundInfo : RoundInfo
    {
        public string BaseConfigName;
        private readonly WayWin[] wayWins;
        private int wayWinCount;
        public ReadOnlySpan<WayWin> WayWins => wayWins.AsSpan(0, wayWinCount);
        public ColorMask MarkerMask;
        public ColorMask TriggeredBonusMask;

        public BaseRoundInfo(int maxWayWins)
        {
            wayWins = new WayWin[maxWayWins];
        }

        public void SetWayWins(ReadOnlySpan<WayWin> wins)
        {
            wins.CopyTo(wayWins);
            wayWinCount = wins.Length;
            Winning = 0;
            foreach (WayWin win in wins) Winning += win.Win;
        }

        public override void Reset()
        {
            base.Reset();
            BaseConfigName = null;
            MarkerMask = ColorMask.None;
            TriggeredBonusMask = ColorMask.None;
            wayWinCount = 0;
        }
    }
}
