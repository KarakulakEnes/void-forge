namespace IdleGame.Army
{
    public struct ArmyCombatStats
    {
        public double health;
        public double armor;
        public double dps;
        public float critChance;
        public float critDamageBonus;
        public float statBonusPercent;
        public float healChance;
        public double healAmount;

        public static ArmyCombatStats operator +(ArmyCombatStats a, ArmyCombatStats b)
        {
            return new ArmyCombatStats
            {
                health = a.health + b.health,
                armor = a.armor + b.armor,
                dps = a.dps + b.dps,
                critChance = a.critChance + b.critChance,
                critDamageBonus = a.critDamageBonus + b.critDamageBonus,
                statBonusPercent = a.statBonusPercent + b.statBonusPercent,
                healChance = a.healChance + b.healChance,
                healAmount = a.healAmount + b.healAmount
            };
        }

        /// <summary>Destek stat bonusu: ordu canı, zırhı ve DPS'ine yüzde olarak eklenir.</summary>
        public ArmyCombatStats WithSupportStatBonusApplied()
        {
            var result = this;
            if (result.statBonusPercent <= 0f)
                return result;

            var mult = 1d + result.statBonusPercent;
            result.health *= mult;
            result.armor *= mult;
            result.dps *= mult;
            return result;
        }

        public double ComputePowerRating()
        {
            return health * 0.05d
                   + armor * 3d
                   + dps * 8d
                   + critChance * 600d
                   + critDamageBonus * 250d
                   + healChance * 400d
                   + healAmount * 2d;
        }
    }
}
