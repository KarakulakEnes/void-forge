using System;

namespace IdleGame.Army
{
    public static class ArmyItemEconomy
    {
        public const float UpgradeRefundRate = 0.65f;

        public static double GetChestUpgradeCost(int chestLevel) =>
            14500d * Math.Pow(1.218d, Math.Max(0, chestLevel));

        public static double GetItemUpgradeCost(ArmyItemInstance item)
        {
            if (!item.IsValid)
                return 0;

            var rarityMult = ItemRarityCatalog.GetStatMultiplier(item.rarity);
            var level = Math.Max(1, item.upgradeLevel);
            var rarityCost = Math.Pow(rarityMult, 1.12d);
            return 40d * rarityCost * Math.Pow(1.225d, level - 1);
        }

        public static double GetSellValue(ArmyItemInstance item)
        {
            if (!item.IsValid)
                return 0;

            var baseValue = ItemRarityCatalog.GetSellBaseValue(item.rarity);
            var levelMult = 1d + (Math.Max(1, item.upgradeLevel) - 1) * 0.1d;
            var upgradeValue = item.upgradeGoldInvested * 0.55d;
            return baseValue * levelMult + upgradeValue;
        }

        public static double GetReplaceRefund(ArmyItemInstance oldItem) =>
            oldItem.IsValid ? oldItem.upgradeGoldInvested * UpgradeRefundRate : 0d;
    }
}
