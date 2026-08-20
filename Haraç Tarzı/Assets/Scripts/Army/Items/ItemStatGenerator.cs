namespace IdleGame.Army
{
    public static class ItemStatGenerator
    {
        const double RarityScale = 0.4d;
        const double UpgradeFlatScale = 0.085d;

        public static ArmyCombatStats Generate(ArmyItemInstance item)
        {
            if (!item.IsValid)
                return default;

            var rarityMult = ItemRarityCatalog.GetStatMultiplier(item.rarity) * RarityScale;
            var upgradeMult = 1d + (item.upgradeLevel - 1) * UpgradeFlatScale;
            var scale = rarityMult * upgradeMult;
            var percentTiers = (item.upgradeLevel - 1) / ArmyClassLevelEconomy.PercentTierInterval;

            return item.classType switch
            {
                ArmyClassType.Tank => GenerateTank(item.slot, scale, percentTiers),
                ArmyClassType.Archer => GenerateArcher(item.slot, scale, percentTiers),
                ArmyClassType.Assassin => GenerateAssassin(item.slot, scale, percentTiers),
                ArmyClassType.Support => GenerateSupport(item.slot, scale, percentTiers),
                _ => default
            };
        }

        static ArmyCombatStats GenerateTank(ItemSlotType slot, double scale, int percentTiers)
        {
            return slot switch
            {
                ItemSlotType.Weapon => Flat(scale, hp: 0, ar: 0.2, dps: 1.2),
                ItemSlotType.Helmet => Flat(scale, hp: 0.3, ar: 1.4, dps: 0),
                ItemSlotType.Armor => Flat(scale, hp: 1.6, ar: 1.1, dps: 0),
                ItemSlotType.Boots => Flat(scale, hp: 0.2, ar: 1.2, dps: 0),
                ItemSlotType.Ring => Flat(scale, hp: 1.1, ar: 0.4, dps: 0),
                ItemSlotType.Accessory => Flat(scale, hp: 0.8, ar: 0.8, dps: 0.3),
                _ => default
            };
        }

        static ArmyCombatStats GenerateArcher(ItemSlotType slot, double scale, int percentTiers)
        {
            return slot switch
            {
                ItemSlotType.Weapon => Flat(scale, hp: 0, ar: 0, dps: 2.2),
                ItemSlotType.Helmet => Flat(scale, hp: 0.2, ar: 0.5, dps: 0.2),
                ItemSlotType.Armor => Flat(scale, hp: 0.6, ar: 0.4, dps: 0.2),
                ItemSlotType.Boots => Flat(scale, hp: 0.15, ar: 0.45, dps: 0.15),
                ItemSlotType.Ring => Flat(scale, hp: 0.15, ar: 0, dps: 0.5),
                ItemSlotType.Accessory => Flat(scale, hp: 0.1, ar: 0.2, dps: 0.9),
                _ => default
            };
        }

        static ArmyCombatStats GenerateAssassin(ItemSlotType slot, double scale, int percentTiers)
        {
            var crit = (float)(0.004f * scale + percentTiers * 0.00085f);
            var critDmg = (float)(0.03f * scale + percentTiers * 0.007f);

            var stats = slot switch
            {
                ItemSlotType.Weapon => Flat(scale, hp: 0, ar: 0, dps: 1.1),
                ItemSlotType.Helmet => Flat(scale, hp: 0.25, ar: 0.35, dps: 0.25),
                ItemSlotType.Armor => Flat(scale, hp: 0.45, ar: 0.45, dps: 0.35),
                ItemSlotType.Boots => Flat(scale, hp: 0.15, ar: 0.3, dps: 0.2),
                ItemSlotType.Ring => Flat(scale, hp: 0, ar: 0, dps: 0.35),
                ItemSlotType.Accessory => Flat(scale, hp: 0.1, ar: 0.1, dps: 0.45),
                _ => default
            };

            stats.critChance += crit;
            stats.critDamageBonus += critDmg;
            return stats;
        }

        static ArmyCombatStats GenerateSupport(ItemSlotType slot, double scale, int percentTiers)
        {
            var bonus = (float)(0.0065f * scale + percentTiers * 0.0022f);
            var heal = (float)(0.0032f * scale + percentTiers * 0.00095f);

            return slot switch
            {
                ItemSlotType.Weapon => Percent(scale, bonus * 0.4f, heal * 0.3f, healAmt: 0.8),
                ItemSlotType.Helmet => Percent(scale, bonus * 0.5f, heal * 0.4f, healAmt: 0.5),
                ItemSlotType.Armor => Percent(scale, bonus * 0.35f, heal * 0.35f, healAmt: 1.2),
                ItemSlotType.Boots => Percent(scale, bonus * 0.35f, heal * 0.35f, healAmt: 0.6),
                ItemSlotType.Ring => Percent(scale, bonus * 0.9f, heal * 0.5f, healAmt: 0.4),
                ItemSlotType.Accessory => Percent(scale, bonus * 0.7f, heal * 0.9f, healAmt: 1.4),
                _ => default
            };
        }

        static ArmyCombatStats Flat(double scale, double hp, double ar, double dps)
        {
            return new ArmyCombatStats
            {
                health = hp * scale * 22d,
                armor = ar * scale * 9.5d,
                dps = dps * scale * 12d
            };
        }

        static ArmyCombatStats Percent(double scale, float bonus, float heal, double healAmt = 0)
        {
            return new ArmyCombatStats
            {
                statBonusPercent = bonus,
                healChance = heal,
                healAmount = healAmt * scale * 2.8d
            };
        }
    }
}
