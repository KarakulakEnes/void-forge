using System;

namespace IdleGame.Army
{
    public struct ArmyClassGrowthDefinition
    {
        public double baseHealth;
        public double baseArmor;
        public double baseDps;
        public double healthPerLevel;
        public double armorPerLevel;
        public double dpsPerLevel;

        public float baseCritChance;
        public float critChancePerTier;
        public float baseCritDamageBonus;
        public float critDamageBonusPerTier;

        public float baseStatBonusPercent;
        public float statBonusPercentPerTier;
        public float baseHealChance;
        public float healChancePerTier;
        public double baseHealAmount;
        public double healAmountPerLevel;

        public int percentTierInterval;
        public double upgradeBaseCost;
        public double upgradeCostGrowth;
    }

    public static class ArmyClassLevelEconomy
    {
        public const int PercentTierInterval = 5;
        public const int MaxLevel = 999;

        public static ArmyClassGrowthDefinition GetDefinition(ArmyClassType type)
        {
            return type switch
            {
                ArmyClassType.Tank => new ArmyClassGrowthDefinition
                {
                    baseHealth = 85d,
                    baseArmor = 12d,
                    baseDps = 2d,
                    healthPerLevel = 15.5d,
                    armorPerLevel = 1.45d,
                    dpsPerLevel = 0.35d,
                    percentTierInterval = PercentTierInterval,
                    upgradeBaseCost = 45d,
                    upgradeCostGrowth = 1.31d
                },
                ArmyClassType.Archer => new ArmyClassGrowthDefinition
                {
                    baseHealth = 16d,
                    baseArmor = 4d,
                    baseDps = 18d,
                    healthPerLevel = 2.8d,
                    armorPerLevel = 0.42d,
                    dpsPerLevel = 2.8d,
                    percentTierInterval = PercentTierInterval,
                    upgradeBaseCost = 42d,
                    upgradeCostGrowth = 1.31d
                },
                ArmyClassType.Assassin => new ArmyClassGrowthDefinition
                {
                    baseHealth = 27d,
                    baseArmor = 6d,
                    baseDps = 6d,
                    healthPerLevel = 4.4d,
                    armorPerLevel = 0.68d,
                    dpsPerLevel = 0.9d,
                    baseCritChance = 0.02f,
                    critChancePerTier = 0.0025f,
                    baseCritDamageBonus = 0.2f,
                    critDamageBonusPerTier = 0.015f,
                    percentTierInterval = PercentTierInterval,
                    upgradeBaseCost = 50d,
                    upgradeCostGrowth = 1.325d
                },
                ArmyClassType.Support => new ArmyClassGrowthDefinition
                {
                    baseStatBonusPercent = 0.01f,
                    statBonusPercentPerTier = 0.0035f,
                    baseHealChance = 0.012f,
                    healChancePerTier = 0.0035f,
                    baseHealAmount = 4d,
                    healAmountPerLevel = 0.75d,
                    percentTierInterval = PercentTierInterval,
                    upgradeBaseCost = 44d,
                    upgradeCostGrowth = 1.31d
                },
                _ => default
            };
        }

        public static ArmyCombatStats GetStatsForLevel(ArmyClassType type, int level)
        {
            if (level < 1)
                level = 1;

            var def = GetDefinition(type);
            var tiers = (level - 1) / Math.Max(1, def.percentTierInterval);
            var steps = level - 1;

            return type switch
            {
                ArmyClassType.Tank => new ArmyCombatStats
                {
                    health = def.baseHealth + steps * def.healthPerLevel,
                    armor = def.baseArmor + steps * def.armorPerLevel,
                    dps = def.baseDps + steps * def.dpsPerLevel
                },
                ArmyClassType.Archer => new ArmyCombatStats
                {
                    health = def.baseHealth + steps * def.healthPerLevel,
                    armor = def.baseArmor + steps * def.armorPerLevel,
                    dps = def.baseDps + steps * def.dpsPerLevel
                },
                ArmyClassType.Assassin => new ArmyCombatStats
                {
                    health = def.baseHealth + steps * def.healthPerLevel,
                    armor = def.baseArmor + steps * def.armorPerLevel,
                    dps = def.baseDps + steps * def.dpsPerLevel,
                    critChance = def.baseCritChance + tiers * def.critChancePerTier,
                    critDamageBonus = def.baseCritDamageBonus + tiers * def.critDamageBonusPerTier
                },
                ArmyClassType.Support => new ArmyCombatStats
                {
                    statBonusPercent = def.baseStatBonusPercent + tiers * def.statBonusPercentPerTier,
                    healChance = def.baseHealChance + tiers * def.healChancePerTier,
                    healAmount = def.baseHealAmount + steps * def.healAmountPerLevel
                },
                _ => default
            };
        }

        public static double GetUpgradeCost(ArmyClassType type, int currentLevel)
        {
            if (currentLevel < 1)
                currentLevel = 1;

            var def = GetDefinition(type);
            return def.upgradeBaseCost * Math.Pow(def.upgradeCostGrowth, currentLevel - 1);
        }
    }
}
