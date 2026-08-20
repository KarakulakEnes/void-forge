using System;
using UnityEngine;

namespace IdleGame.Core
{
    public static class CardCurrencyEconomy
    {
        public const float LuckyItemCardDropChance = 0.12f;

        /// <summary>İlk kez geçilen aşamada: çoğunlukla 2-3, şansla 5-10 eşya kartı.</summary>
        public static int RollCampaignItemCardDrop(int stage, bool isBoss)
        {
            int amount;
            if (UnityEngine.Random.value < LuckyItemCardDropChance)
                amount = UnityEngine.Random.Range(5, 11);
            else
                amount = UnityEngine.Random.Range(2, 4);

            if (isBoss)
                amount += 1;

            return Math.Max(1, amount);
        }

        public static string GetItemCardDropPreviewText() => "2-3 eşya kartı (şansla 5-10)";

        public const int ChestOpenItemCardCost = 1;
        public const int PetChestOpenPetCardCost = 1;

        public static int GetPetChestOpenPetCardCost(int totalOpens) => PetChestOpenPetCardCost;
    }
}
