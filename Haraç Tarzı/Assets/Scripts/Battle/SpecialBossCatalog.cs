using IdleGame.Army;

namespace IdleGame.Battle
{
    public static class SpecialBossCatalog
    {
        public static string GetDisplayName(SpecialBossType type) => type switch
        {
            SpecialBossType.Immortal => "Ölümsüz Colossus",
            SpecialBossType.ItemCard => "Hollow Butcher",
            SpecialBossType.PetCard => "Plague Beast",
            _ => "Boss"
        };

        public static string GetDescription(SpecialBossType type) => type switch
        {
            SpecialBossType.Immortal => "30 sn boyunca hasar vur (boss seni vurmaz). Ödül: toplam hasara göre altın.",
            SpecialBossType.ItemCard => "Yenince eşya kartı. Seviye sonsuz; her zafer +1 seviye.",
            SpecialBossType.PetCard => "Yenince pet kartı. Seviye sonsuz; her zafer +1 seviye.",
            _ => ""
        };

        public static int GetUnlockCampaignStage(SpecialBossType type) => type switch
        {
            SpecialBossType.Immortal => 0,
            SpecialBossType.ItemCard => SpecialBossEconomy.ItemBossUnlockStage,
            SpecialBossType.PetCard => SpecialBossEconomy.PetBossUnlockStage,
            _ => 99999
        };

        public static ArmyCombatStats GetImmortalBossStats(int highestCampaignCleared)
        {
            var refStage = System.Math.Max(50, highestCampaignCleared);
            var baseStats = CampaignCatalog.GetStage(refStage).enemyStats;
            return new ArmyCombatStats
            {
                health = System.Math.Max(1e12d, baseStats.health * 5000d),
                armor = baseStats.armor * 0.35d,
                dps = 0d,
                critChance = 0f,
                critDamageBonus = 0f,
                healChance = 0f,
                healAmount = 0d
            };
        }

        public static ArmyCombatStats GetLevelBossStats(SpecialBossType type, int level)
        {
            level = System.Math.Max(1, level);
            var equivalentStage = GetLevelBossEquivalentStage(type, level);
            var stats = CampaignCatalog.GetStage(equivalentStage).enemyStats;

            if (type == SpecialBossType.ItemCard)
            {
                stats.health *= 1.05d;
                stats.dps *= 1.02d;
            }
            else if (type == SpecialBossType.PetCard)
            {
                stats.health *= 0.82d;
                stats.dps *= 0.78d;
                stats.armor *= 0.88d;
            }

            return stats;
        }

        static int GetLevelBossEquivalentStage(SpecialBossType type, int level)
        {
            var unlock = GetUnlockCampaignStage(type);

            if (type == SpecialBossType.PetCard)
            {
                // 300 boss'u yeni kesen oyuncu için lv1 ~ sv270 (boss tekrarı değil)
                var stage = unlock - 30 + (level - 1) * 2;
                return System.Math.Max(1, stage);
            }

            if (type == SpecialBossType.ItemCard)
            {
                var stage = unlock - 12 + (level - 1) * 3;
                return System.Math.Max(1, stage);
            }

            return unlock + (level - 1) * 4;
        }
    }
}
