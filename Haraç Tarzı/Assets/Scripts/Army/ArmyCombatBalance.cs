using System;

namespace IdleGame.Army
{
    /// <summary>Savaş hasarı, krit ve iyileştirme tavanları.</summary>
    public static class ArmyCombatBalance
    {
        public const double DamageScale = 0.33d;
        public const double ArmorScale = 0.52d;
        public const float MaxCritChance = 0.65f;
        public const float MaxCritDamageBonus = 4.5f;
        public const float MaxHealChance = 0.38f;

        public static ArmyCombatStats NormalizeForCombat(ArmyCombatStats stats)
        {
            stats.dps = Math.Max(0d, stats.dps) * DamageScale;
            stats.armor = Math.Max(0d, stats.armor) * ArmorScale;
            stats.critChance = Math.Min(stats.critChance, MaxCritChance);
            stats.critDamageBonus = Math.Min(stats.critDamageBonus, MaxCritDamageBonus);
            stats.healChance = Math.Min(stats.healChance, MaxHealChance);
            return stats;
        }
    }
}
