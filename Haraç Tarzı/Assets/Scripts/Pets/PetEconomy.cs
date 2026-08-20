using System;
using IdleGame.Army;

namespace IdleGame.Pets
{
    public static class PetEconomy
    {
        public const int MaxLevel = 1000;

        /// <summary>index = mevcut yıldız → bir sonraki yıldız için gereken parça.</summary>
        public static readonly int[] ShardsForNextStar =
        {
            0, 15, 40, 90, 180
        };

        public static double GetLevelUpgradeCost(PetType type, int currentLevel)
        {
            var index = (int)type;
            return 12000d * (1d + index * 0.15d) * Math.Pow(1.16d, Math.Max(0, currentLevel));
        }

        public static int GetShardsRequiredForNextStar(int currentStars)
        {
            if (currentStars < 1 || currentStars >= PetCatalog.MaxStars)
                return 0;

            if (currentStars < 0 || currentStars >= ShardsForNextStar.Length)
                return 0;

            return ShardsForNextStar[currentStars];
        }

        public static ArmyCombatStats GetBaseStatsForLevel(int level)
        {
            level = Math.Max(1, Math.Min(MaxLevel, level));
            var lv = level;
            return new ArmyCombatStats
            {
                health = 180d + lv * 32d + Math.Pow(lv, 1.14d) * 14d,
                armor = 35d + lv * 5.8d + Math.Pow(lv, 1.08d) * 2.5d,
                dps = 28d + lv * 2.6d + Math.Pow(lv, 1.1d) * 1.4d
            };
        }
    }
}
