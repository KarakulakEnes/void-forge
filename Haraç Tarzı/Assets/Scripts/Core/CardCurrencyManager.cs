using System;
using UnityEngine;

namespace IdleGame.Core
{
    public class CardCurrencyManager : MonoBehaviour
    {
        public static CardCurrencyManager Instance { get; private set; }

        public int ItemCards { get; private set; }
        public int PetCards { get; private set; }

        public event Action<int> OnItemCardsChanged;
        public event Action<int> OnPetCardsChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void SetFromSave(int itemCards, int petCards)
        {
            ItemCards = Math.Max(0, itemCards);
            PetCards = Math.Max(0, petCards);
            OnItemCardsChanged?.Invoke(ItemCards);
            OnPetCardsChanged?.Invoke(PetCards);
        }

        public void AddItemCards(int amount)
        {
            if (amount <= 0)
                return;

            ItemCards += amount;
            OnItemCardsChanged?.Invoke(ItemCards);
        }

        public void AddPetCards(int amount)
        {
            if (amount <= 0)
                return;

            PetCards += amount;
            OnPetCardsChanged?.Invoke(PetCards);
        }

        public bool TrySpendItemCards(int amount)
        {
            if (amount <= 0 || ItemCards < amount)
                return false;

            ItemCards -= amount;
            OnItemCardsChanged?.Invoke(ItemCards);
            return true;
        }

        public bool TrySpendPetCards(int amount)
        {
            if (amount <= 0 || PetCards < amount)
                return false;

            PetCards -= amount;
            OnPetCardsChanged?.Invoke(PetCards);
            return true;
        }
    }
}
