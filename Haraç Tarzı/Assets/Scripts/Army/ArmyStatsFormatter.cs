using IdleGame.Core;

namespace IdleGame.Army
{
    public static class ArmyStatsFormatter
    {
        public static string FormatValue(double value) => NumberFormatUtility.Format(value);

        public static string FormatPercent(float ratio) => (ratio * 100f).ToString("0.#") + "%";

        public static string FormatSignedPercent(float ratio) => "+" + FormatPercent(ratio);

        public static string FormatEquipmentSummary(ArmyCombatStats stats)
        {
            if (stats.health > 0.01d || stats.armor > 0.01d || stats.dps > 0.01d)
                return "Can " + FormatValue(stats.health) + " · Zırh " + FormatValue(stats.armor) + " · DPS " + FormatValue(stats.dps);

            if (stats.critChance > 0.0001f || stats.critDamageBonus > 0.0001f)
                return "Krit " + FormatPercent(stats.critChance) + " · Krit hasar " + FormatSignedPercent(stats.critDamageBonus);

            if (stats.statBonusPercent > 0.0001f || stats.healChance > 0.0001f)
                return "Ordu " + FormatSignedPercent(stats.statBonusPercent) + " Can/Zırh/DPS · İyileşme " + FormatPercent(stats.healChance);

            return "—";
        }
    }
}
