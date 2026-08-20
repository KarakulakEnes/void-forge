using System;

namespace IdleGame.Army
{
    public static class ArmyUpgradeBatchEconomy
    {
        public static int ClampUpgradeCount(int requested, int currentLevel, int maxLevel)
        {
            if (requested < 1)
                requested = 1;

            if (maxLevel > 0)
                requested = Math.Min(requested, Math.Max(0, maxLevel - currentLevel));

            return requested;
        }

        public static double GetClassBulkUpgradeCost(ArmyClassType type, int currentLevel, int count)
        {
            count = ClampUpgradeCount(count, currentLevel, ArmyClassLevelEconomy.MaxLevel);
            if (count <= 0)
                return 0;

            var total = 0d;
            var level = currentLevel;
            for (var i = 0; i < count; i++)
            {
                total += ArmyClassLevelEconomy.GetUpgradeCost(type, level);
                level++;
            }

            return total;
        }

        public static double GetItemBulkUpgradeCost(ArmyItemInstance item, int count)
        {
            if (!item.IsValid || count < 1)
                return 0;

            var total = 0d;
            var level = Math.Max(1, item.upgradeLevel);
            var rarity = item.rarity;

            for (var i = 0; i < count; i++)
            {
                var step = new ArmyItemInstance
                {
                    rarity = rarity,
                    upgradeLevel = level
                };
                total += ArmyItemEconomy.GetItemUpgradeCost(step);
                level++;
            }

            return total;
        }
    }
}
