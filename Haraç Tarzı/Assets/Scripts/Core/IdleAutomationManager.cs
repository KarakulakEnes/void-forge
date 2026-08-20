using System;
using IdleGame.Battle;
using UnityEngine;

namespace IdleGame.Core
{
    public class IdleAutomationManager : MonoBehaviour
    {
        public static IdleAutomationManager Instance { get; private set; }

        [SerializeField] IdleGameBalanceTable balanceTable;

        readonly bool[] automated = new bool[10];

        public event Action OnAutomationChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (balanceTable == null)
                balanceTable = Resources.Load<IdleGameBalanceTable>("IdleGameBalance");
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool IsAutomated(int rowNumber)
        {
            var index = rowNumber - 1;
            return index >= 0 && index < automated.Length && automated[index];
        }

        public bool TryGetAutomationCost(int rowNumber, out double cost)
        {
            cost = 0;
            var table = balanceTable != null
                ? balanceTable
                : Resources.Load<IdleGameBalanceTable>("IdleGameBalance");

            if (table == null || !table.TryGetRow(rowNumber, out var entry))
                return false;

            cost = entry.automationCost;
            return true;
        }

        public void ResetAllAutomation()
        {
            var changed = false;
            for (var i = 0; i < automated.Length; i++)
            {
                if (!automated[i])
                    continue;

                automated[i] = false;
                changed = true;
            }

            if (changed)
                OnAutomationChanged?.Invoke();
        }

        public void ApplyAutomationSave(bool[] states)
        {
            if (states == null)
                return;

            var changed = false;
            for (var i = 0; i < automated.Length && i < states.Length; i++)
            {
                if (automated[i] == states[i])
                    continue;

                automated[i] = states[i];
                changed = true;
            }

            if (changed)
                OnAutomationChanged?.Invoke();
        }

        public bool TryPurchaseAutomation(int rowNumber)
        {
            if (IsAutomated(rowNumber))
                return false;

            if (CampaignManager.Instance != null &&
                !CampaignManager.Instance.IsRowUnlockedByCampaign(rowNumber))
                return false;

            if (!TryGetAutomationCost(rowNumber, out var cost))
                return false;

            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(cost))
                return false;

            var index = rowNumber - 1;
            if (index < 0 || index >= automated.Length)
                return false;

            automated[index] = true;
            OnAutomationChanged?.Invoke();
            return true;
        }

        public string GetRowDisplayName(int rowNumber) => IdleRowDisplayNames.Get(rowNumber);
    }
}
