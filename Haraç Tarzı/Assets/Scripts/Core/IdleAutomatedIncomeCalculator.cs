using System;
using IdleGame.Units;
using UnityEngine;

namespace IdleGame.Core
{
    /// <summary>Otomatik kazanç satırlarından saniyelik gelir (reklam ödülü önizlemesi).</summary>
    public static class IdleAutomatedIncomeCalculator
    {
        public static double GetAutomatedGoldPerSecond()
        {
            var units = UnityEngine.Object.FindObjectsByType<IncomeUnit>(FindObjectsInactive.Exclude);
            var total = 0d;

            foreach (var unit in units)
            {
                if (unit == null || !unit.IsAutomated || !unit.IsUnlocked || !unit.IsCampaignGateOpen)
                    continue;

                var duration = unit.CurrentCycleDuration;
                if (duration <= 0.001f)
                    continue;

                total += unit.CurrentReward / duration;
            }

            return total;
        }

        public static double GetRewardForDurationSeconds(double seconds) =>
            Math.Max(0d, GetAutomatedGoldPerSecond() * Math.Max(0d, seconds));
    }
}
