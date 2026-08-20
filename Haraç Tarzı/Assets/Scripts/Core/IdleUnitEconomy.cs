using System;
using UnityEngine;

namespace IdleGame.Core
{
    public static class IdleUnitEconomy
    {
        public const float OfflineEarningsMultiplier = 0.3f;
        public const float MinVisualCycleDuration = 0.35f;
        public const int MaxCyclesPerFrame = 48;

        public static readonly int[] CycleHalvingLevels = { 25, 50, 75, 100, 200, 300, 400, 500, 600, 700, 800, 900, 1000 };

        public static double RewardAtLevel(
            RewardCurveType curve,
            double baseReward,
            float rewardGrowth,
            int level)
        {
            if (level < 1)
                return 0;

            return curve switch
            {
                RewardCurveType.LinearByLevel => baseReward * level,
                RewardCurveType.Accelerating => baseReward * level * Math.Pow(rewardGrowth, level - 1),
                RewardCurveType.Exponential => baseReward * Math.Pow(rewardGrowth, level - 1),
                _ => baseReward * level
            };
        }

        public static double UpgradeCostForLevel(double unlockCost, double upgradeBase, float upgradeGrowth, int level)
        {
            if (level < 0)
                level = 0;
            if (level == 0)
                return unlockCost;
            return upgradeBase * Math.Pow(upgradeGrowth, level - 1);
        }

        public static int CountSpeedHalvings(int level)
        {
            if (level < 1)
                return 0;

            var count = 0;
            for (var i = 0; i < CycleHalvingLevels.Length; i++)
            {
                if (level >= CycleHalvingLevels[i])
                    count++;
            }

            return count;
        }

        public static int CountGlobalSpeedHalvings(int[] rowLevels)
        {
            if (rowLevels == null || rowLevels.Length == 0)
                return 0;

            var count = 0;
            for (var t = 0; t < CycleHalvingLevels.Length; t++)
            {
                var threshold = CycleHalvingLevels[t];
                var allMeet = true;

                for (var i = 0; i < rowLevels.Length; i++)
                {
                    if (rowLevels[i] < threshold)
                    {
                        allMeet = false;
                        break;
                    }
                }

                if (allMeet)
                    count++;
            }

            return count;
        }

        public static float CycleDurationAtLevel(float baseCycleDuration, int level, int extraGlobalHalvings = 0)
        {
            if (level < 1)
                return baseCycleDuration;

            var halvings = CountSpeedHalvings(level) + extraGlobalHalvings;
            return baseCycleDuration * Mathf.Pow(0.5f, halvings);
        }

        public static void ClampGrowth(ref float rewardGrowth, ref float upgradeGrowth)
        {
            rewardGrowth = Mathf.Max(1.01f, rewardGrowth);
            upgradeGrowth = Mathf.Max(1.05f, upgradeGrowth);
        }
    }
}
