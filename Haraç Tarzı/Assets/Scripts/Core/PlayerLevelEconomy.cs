using System;

namespace IdleGame.Core
{
    /// <summary>
    /// Ömür boyu altın = XP. Seviye eşikleri üstel; her seviye kazanç yüzdesi ekler.
    /// </summary>
    public static class PlayerLevelEconomy
    {
        public const double BaseXpToAdvance = 200_000d;
        public const double LevelXpGrowth = 1.42d;
        public const float BaseBonusPerLevel = 0.015f;

        public static float GetEffectiveBonusPerLevel(float upgradeBonusAdd = 0f) =>
            BaseBonusPerLevel + Math.Max(0f, upgradeBonusAdd);

        public static float GetEarningsMultiplier(int playerLevel, float upgradeBonusAdd = 0f)
        {
            if (playerLevel < 1)
                playerLevel = 1;

            var bonus = GetEffectiveBonusPerLevel(upgradeBonusAdd);
            return 1f + (playerLevel - 1) * bonus;
        }

        public static float GetBonusPercent(int playerLevel, float upgradeBonusAdd = 0f) =>
            (playerLevel - 1) * GetEffectiveBonusPerLevel(upgradeBonusAdd) * 100f;

        /// <summary>Bu seviyeye ulaşmak için gereken toplam ömür boyu XP (seviye 1 = 0).</summary>
        public static double GetTotalXpRequiredForLevel(int level)
        {
            if (level <= 1)
                return 0;

            var g = LevelXpGrowth;
            if (Math.Abs(g - 1d) < 0.0001d)
                return BaseXpToAdvance * (level - 1);

            return BaseXpToAdvance * (Math.Pow(g, level - 1) - 1d) / (g - 1d);
        }

        /// <summary>level → level+1 için gereken XP (kümülatif değil).</summary>
        public static double GetXpToAdvanceFromLevel(int level)
        {
            if (level < 1)
                level = 1;

            return BaseXpToAdvance * Math.Pow(LevelXpGrowth, level - 1);
        }

        public static int GetLevelForTotalXp(double totalXp)
        {
            if (totalXp <= 0)
                return 1;

            var g = LevelXpGrowth;
            if (totalXp < BaseXpToAdvance)
                return 1;

            var ratio = 1d + totalXp * (g - 1d) / BaseXpToAdvance;
            if (ratio <= 1d)
                return 1;

            var level = 1 + (int)Math.Floor(Math.Log(ratio) / Math.Log(g));
            while (GetTotalXpRequiredForLevel(level + 1) <= totalXp)
                level++;

            while (level > 1 && GetTotalXpRequiredForLevel(level) > totalXp)
                level--;

            return Math.Max(1, level);
        }

        public static double GetXpProgressInCurrentLevel(double totalXp, int playerLevel)
        {
            if (playerLevel < 1)
                playerLevel = 1;

            var floor = GetTotalXpRequiredForLevel(playerLevel);
            return Math.Max(0, totalXp - floor);
        }

        public static double GetXpNeededForNextLevel(int playerLevel) =>
            GetXpToAdvanceFromLevel(Math.Max(1, playerLevel));

        /// <summary>Eski rebirth kaydından minimum seviye (ilerleme kaybı olmasın).</summary>
        public static int MigrateLevelFromRebirthSave(
            double lifetimeGoldEarned,
            double goldSinceLastRebirth,
            int rebirthPoints)
        {
            var fromXp = GetLevelForTotalXp(Math.Max(0, lifetimeGoldEarned));
            var fromRebirth = rebirthPoints + CountLegacyClaimablePoints(goldSinceLastRebirth, rebirthPoints);
            return Math.Max(fromXp, Math.Max(1, fromRebirth));
        }

        static int CountLegacyClaimablePoints(double sinceRebirthGold, int ownedPoints)
        {
            const double baseGold = 400_000d;
            const double increment = 10_000d;

            var remaining = sinceRebirthGold;
            var claimable = 0;
            var pointIndex = ownedPoints + 1;

            while (remaining >= baseGold + (pointIndex - 1) * increment)
            {
                remaining -= baseGold + (pointIndex - 1) * increment;
                claimable++;
                pointIndex++;
            }

            return claimable;
        }
    }
}
