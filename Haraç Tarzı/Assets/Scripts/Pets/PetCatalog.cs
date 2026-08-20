using System;

namespace IdleGame.Pets
{
    public struct PetDefinition
    {
        public PetType type;
        public string displayName;
        public string description;
        public PetBuffType buffType;
        public float specialMin;
        public float specialMax;
    }

    public static class PetCatalog
    {
        public const int Count = 5;
        public const int MaxStars = 5;
        public const int UnlockCampaignStage = 300;

        public static PetDefinition Get(PetType type) => Definitions[(int)type];

        public static float GetSpecialStrength(PetType type, int stars)
        {
            var def = Get(type);
            stars = Math.Max(1, Math.Min(MaxStars, stars));
            var t = (stars - 1) / (float)(MaxStars - 1);
            return def.specialMin + (def.specialMax - def.specialMin) * t;
        }

        static readonly PetDefinition[] Definitions =
        {
            new()
            {
                type = PetType.SparkImp,
                displayName = "Kıvılcım Cin",
                description = "Ekstra kombo vuruşu şansı",
                buffType = PetBuffType.Combo,
                specialMin = 0.08f,
                specialMax = 0.70f
            },
            new()
            {
                type = PetType.ShadowMote,
                displayName = "Gölge Tozu",
                description = "Gelen hasarı kaçırma şansı",
                buffType = PetBuffType.Dodge,
                specialMin = 0.07f,
                specialMax = 0.70f
            },
            new()
            {
                type = PetType.IronCub,
                displayName = "Demir Yavru",
                description = "Ordu canı bonusu",
                buffType = PetBuffType.HealthPercent,
                specialMin = 0.08f,
                specialMax = 0.55f
            },
            new()
            {
                type = PetType.BloodFang,
                displayName = "Kan Diş",
                description = "Ordu DPS bonusu",
                buffType = PetBuffType.DpsPercent,
                specialMin = 0.08f,
                specialMax = 0.58f
            },
            new()
            {
                type = PetType.StoneWard,
                displayName = "Taş Koruyucu",
                description = "Ordu zırhı bonusu",
                buffType = PetBuffType.ArmorPercent,
                specialMin = 0.07f,
                specialMax = 0.50f
            }
        };
    }
}
