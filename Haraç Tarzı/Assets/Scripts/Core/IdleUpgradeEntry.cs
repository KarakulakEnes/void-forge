using System;

namespace IdleGame.Core
{
    [Serializable]
    public struct IdleUpgradeEntry
    {
        public int id;
        public double cost;
        public IdleUpgradeEffectType effectType;
        public int rowNumber;
        public double incomeMultiplier;
        public float levelBonusAdd;

        public string GetTitle()
        {
            return effectType switch
            {
                IdleUpgradeEffectType.RowIncomeMultiplier => IdleRowDisplayNames.Get(rowNumber) + " geliri",
                IdleUpgradeEffectType.AllRowsIncomeMultiplier => "Tüm ticaret yolları",
                IdleUpgradeEffectType.LevelBonusPerLevel => "Seviye bonus gücü",
                _ => "Geliştirme"
            };
        }

        public string GetSubtitle()
        {
            return effectType switch
            {
                IdleUpgradeEffectType.RowIncomeMultiplier => "Kazanç x" + FormatMultiplier(incomeMultiplier),
                IdleUpgradeEffectType.AllRowsIncomeMultiplier => "Kazanç x" + FormatMultiplier(incomeMultiplier),
                IdleUpgradeEffectType.LevelBonusPerLevel =>
                    "Seviye başı +%" + (levelBonusAdd * 100f).ToString("0") + " ekstra",
                _ => string.Empty
            };
        }

        static string FormatMultiplier(double mult) =>
            Math.Abs(mult - Math.Round(mult)) < 0.001d
                ? ((long)Math.Round(mult)).ToString()
                : mult.ToString("0.#");
    }
}
