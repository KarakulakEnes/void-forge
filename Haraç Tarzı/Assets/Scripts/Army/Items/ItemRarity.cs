using UnityEngine;

namespace IdleGame.Army
{
    /// <summary>22 tier. Sandık drop dağılımı: <see cref="ChestRarityTable"/> (5'li pencere, yeni tier ~%2).</summary>
    public enum ItemRarity
    {
        Kirlik = 0,
        Pasli = 1,
        Demir = 2,
        Bronz = 3,
        Gumus = 4,
        Parlak = 5,
        Yesim = 6,
        Safir = 7,
        Alev = 8,
        Golge = 9,
        Yildiz = 10,
        Kadim = 11,
        Runik = 12,
        Kanli = 13,
        Karanlik = 14,
        Harap = 15,
        Lanetli = 16,
        Olumsuz = 17,
        Bosluk = 18,
        Titan = 19,
        Ejder = 20,
        Kiyamet = 21
    }

    public static class ItemRarityCatalog
    {
        public const int Count = 22;
        const double LegacyTierGrowth = 1.19d;
        const double ExtendedTierGrowth = 1.13d;

        static readonly string[] DisplayNames =
        {
            "Kırık", "Paslı", "Demir", "Bronz", "Gümüş", "Parlak", "Yeşim", "Safir", "Alev", "Gölge", "Yıldız", "Kadim",
            "Runik", "Kanlı", "Karanlık", "Harap", "Lanetli", "Ölümsüz", "Boşluk", "Titan", "Ejder", "Kıyamet"
        };

        static readonly Color[] Colors =
        {
            new(0.55f, 0.55f, 0.55f),
            new(0.62f, 0.58f, 0.52f),
            new(0.7f, 0.72f, 0.75f),
            new(0.72f, 0.5f, 0.32f),
            new(0.78f, 0.82f, 0.88f),
            new(0.95f, 0.82f, 0.28f),
            new(0.35f, 0.78f, 0.45f),
            new(0.32f, 0.55f, 0.92f),
            new(0.95f, 0.42f, 0.18f),
            new(0.55f, 0.35f, 0.78f),
            new(0.55f, 0.88f, 0.98f),
            new(0.98f, 0.55f, 0.95f),
            new(0.85f, 0.72f, 0.42f),
            new(0.88f, 0.22f, 0.22f),
            new(0.42f, 0.28f, 0.38f),
            new(0.58f, 0.48f, 0.4f),
            new(0.62f, 0.18f, 0.55f),
            new(0.35f, 0.88f, 0.72f),
            new(0.22f, 0.18f, 0.42f),
            new(0.78f, 0.65f, 0.28f),
            new(0.95f, 0.35f, 0.15f),
            new(1f, 0.92f, 0.35f)
        };

        public static string GetDisplayName(ItemRarity rarity)
        {
            var index = (int)rarity;
            if (index < 0 || index >= Count)
                return rarity.ToString();

            return DisplayNames[index];
        }

        public static Color GetColor(ItemRarity rarity)
        {
            var index = (int)rarity;
            if (index < 0 || index >= Count)
                return Color.white;

            return Colors[index];
        }

        public static double GetStatMultiplier(ItemRarity rarity)
        {
            var index = (int)rarity;
            if (index < 0)
                return 1d;

            if (index <= (int)ItemRarity.Kadim)
                return System.Math.Pow(LegacyTierGrowth, index);

            var kadimMult = System.Math.Pow(LegacyTierGrowth, (int)ItemRarity.Kadim);
            return kadimMult * System.Math.Pow(ExtendedTierGrowth, index - (int)ItemRarity.Kadim);
        }

        public static double GetSellBaseValue(ItemRarity rarity) =>
            420d * GetStatMultiplier(rarity);
    }
}
