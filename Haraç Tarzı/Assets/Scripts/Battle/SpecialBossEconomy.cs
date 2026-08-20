using System;
using IdleGame.Core;

namespace IdleGame.Battle
{
    public static class SpecialBossEconomy
    {
        public const int DailyFreeAttempts = 2;
        public const int DailyAdAttemptsMax = 2;
        public const float ImmortalDurationSeconds = 30f;
        public const int ItemBossUnlockStage = 150;
        public const int PetBossUnlockStage = 300;

        public static int GetMaxAttemptsToday(int adWatchesToday) =>
            DailyFreeAttempts + Math.Min(DailyAdAttemptsMax, Math.Max(0, adWatchesToday));

        public static int GetRemainingAttempts(int fightsToday, int adWatchesToday) =>
            Math.Max(0, GetMaxAttemptsToday(adWatchesToday) - Math.Max(0, fightsToday));

        public static bool CanWatchAdForAttempt(int fightsToday, int adWatchesToday) =>
            adWatchesToday < DailyAdAttemptsMax &&
            GetRemainingAttempts(fightsToday, adWatchesToday) <= 0 &&
            fightsToday < DailyFreeAttempts + DailyAdAttemptsMax;

        /// <summary>
        /// 30 sn hasar → altın. Hasar/kampanya ilerlemesiyle üstel büyür;
        /// geç oyun (~sv200, ~18–20k hasar) güçlü koşuda ~0.8–1.2B hedeflenir.
        /// </summary>
        public static double GetImmortalGoldReward(double damageDealt, int highestCampaignCleared)
        {
            var stage = Math.Max(1, highestCampaignCleared);
            var campaignGold = CampaignCatalog.GetStage(stage).goldReward;
            var minReward = campaignGold * 0.25d;
            var maxReward = campaignGold * (180d + stage * 3.2d);

            if (damageDealt <= 0d)
                return minReward;

            var benchmark = GetImmortalBenchmarkDamage(stage);
            var ratio = damageDealt / Math.Max(1d, benchmark);
            var multiplier = 0.4d + Math.Pow(ratio, 1.32d) * 8.2d;
            var reward = campaignGold * multiplier;

            return Math.Min(maxReward, Math.Max(minReward, reward));
        }

        /// <summary>Ölümsüz boss zırhı yüzünden düşük sayılan hasarlar için düşük benchmark.</summary>
        static double GetImmortalBenchmarkDamage(int stage) =>
            12d * Math.Pow(stage, 0.62d) + stage * 4.5d;

        public static int GetItemCardBossReward(int level)
        {
            level = Math.Max(1, level);
            return 3 + (int)Math.Floor(Math.Pow(level, 0.52d));
        }

        public static int GetPetCardBossReward(int level)
        {
            level = Math.Max(1, level);
            return 1 + (int)Math.Floor(Math.Log(level + 1d) * 1.75d);
        }

        public static string GetItemCardRewardPreview(int level) =>
            GetItemCardBossReward(level) + " eşya kartı";

        public static string GetPetCardRewardPreview(int level) =>
            GetPetCardBossReward(level) + " pet kartı";
    }
}
