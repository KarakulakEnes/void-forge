using UnityEngine;

namespace IdleGame.Army
{
    public struct ArmyClassInfo
    {
        public ArmyClassType type;
        public string displayName;
        public string roleLabel;
        public string iconGlyph;
        public Color portraitColor;
        public Color accentColor;
    }

    public static class ArmyClassCatalog
    {
        public const int ClassCount = 4;

        static ArmyClassInfo[] entries;

        public static ArmyClassInfo[] All
        {
            get
            {
                if (entries == null)
                    entries = Build();
                return entries;
            }
        }

        public static ArmyClassInfo Get(ArmyClassType type) => All[(int)type];

        static ArmyClassInfo[] Build()
        {
            return new[]
            {
                new ArmyClassInfo
                {
                    type = ArmyClassType.Tank,
                    displayName = "Tank",
                    roleLabel = "Ön hat · dayanıklı",
                    iconGlyph = "T",
                    portraitColor = new Color(0.28f, 0.38f, 0.52f, 1f),
                    accentColor = new Color(0.42f, 0.55f, 0.72f, 1f)
                },
                new ArmyClassInfo
                {
                    type = ArmyClassType.Archer,
                    displayName = "Okçu",
                    roleLabel = "Uzaktan · hızlı saldırı",
                    iconGlyph = "O",
                    portraitColor = new Color(0.22f, 0.42f, 0.32f, 1f),
                    accentColor = new Color(0.38f, 0.68f, 0.48f, 1f)
                },
                new ArmyClassInfo
                {
                    type = ArmyClassType.Assassin,
                    displayName = "Suikastçi",
                    roleLabel = "Kritik · tek hedef",
                    iconGlyph = "S",
                    portraitColor = new Color(0.38f, 0.22f, 0.42f, 1f),
                    accentColor = new Color(0.62f, 0.38f, 0.68f, 1f)
                },
                new ArmyClassInfo
                {
                    type = ArmyClassType.Support,
                    displayName = "Destek",
                    roleLabel = "İyileştirme · güçlendirme",
                    iconGlyph = "+",
                    portraitColor = new Color(0.32f, 0.38f, 0.48f, 1f),
                    accentColor = new Color(0.55f, 0.72f, 0.88f, 1f)
                }
            };
        }
    }
}
