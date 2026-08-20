using System;
using UnityEngine;

namespace IdleGame.Core
{
    public class CurrencyManager : MonoBehaviour
    {
        public static CurrencyManager Instance { get; private set; }

        [SerializeField] double startingMoney;

        public double Money { get; private set; }
        public event Action<double> OnMoneyChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (IdleGameSaveManager.Instance != null &&
                IdleGameSaveManager.Instance.TryGetInitialMoney(out var savedMoney))
                Money = savedMoney;
            else
                Money = startingMoney;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void SetMoney(double amount)
        {
            Money = Math.Max(0, amount);
            OnMoneyChanged?.Invoke(Money);
        }

        public void Add(double amount)
        {
            if (amount <= 0)
                return;

            Money += amount;
            PlayerLevelManager.Instance?.RegisterEarnings(amount);
            OnMoneyChanged?.Invoke(Money);
        }

        public bool TrySpend(double amount)
        {
            if (amount <= 0 || Money < amount)
                return false;

            Money -= amount;
            OnMoneyChanged?.Invoke(Money);
            return true;
        }
    }
}
