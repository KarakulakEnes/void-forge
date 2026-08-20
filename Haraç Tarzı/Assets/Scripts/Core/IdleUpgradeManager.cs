using System;
using IdleGame.Battle;
using UnityEngine;

namespace IdleGame.Core
{
    public class IdleUpgradeManager : MonoBehaviour
    {
        public static IdleUpgradeManager Instance { get; private set; }

        readonly bool[] purchased = new bool[IdleUpgradeCatalog.Count];
        readonly double[] rowMultipliers = new double[IdleGameSaveData.RowCount];
        double allRowsMultiplier = 1d;
        float levelBonusAdd;

        public event Action OnUpgradesChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            RebuildMultipliers();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool IsPurchased(int upgradeId)
        {
            return upgradeId >= 0 && upgradeId < purchased.Length && purchased[upgradeId];
        }

        public bool TryPurchase(int upgradeId)
        {
            if (IsPurchased(upgradeId))
                return false;

            var entry = IdleUpgradeCatalog.Get(upgradeId);
            if (entry.cost <= 0 && entry.effectType == default)
                return false;

            if (entry.effectType == IdleUpgradeEffectType.RowIncomeMultiplier &&
                CampaignManager.Instance != null &&
                !CampaignManager.Instance.IsRowUnlockedByCampaign(entry.rowNumber))
                return false;

            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(entry.cost))
                return false;

            purchased[upgradeId] = true;
            RebuildMultipliers();
            OnUpgradesChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
            return true;
        }

        public double GetIncomeMultiplierForRow(int rowNumber)
        {
            var index = rowNumber - 1;
            if (index < 0 || index >= rowMultipliers.Length)
                return allRowsMultiplier;

            return rowMultipliers[index] * allRowsMultiplier;
        }

        public float GetLevelBonusAdd() => levelBonusAdd;

        public void ResetAllUpgrades()
        {
            var changed = false;
            for (var i = 0; i < purchased.Length; i++)
            {
                if (!purchased[i])
                    continue;

                purchased[i] = false;
                changed = true;
            }

            if (!changed)
                return;

            RebuildMultipliers();
            OnUpgradesChanged?.Invoke();
        }

        public void ApplyUpgradeSave(bool[] states)
        {
            if (states == null)
                return;

            var changed = false;
            for (var i = 0; i < purchased.Length && i < states.Length; i++)
            {
                if (purchased[i] == states[i])
                    continue;

                purchased[i] = states[i];
                changed = true;
            }

            RebuildMultipliers();
            if (changed)
                OnUpgradesChanged?.Invoke();
        }

        public bool[] CapturePurchasedStates()
        {
            var copy = new bool[purchased.Length];
            Array.Copy(purchased, copy, purchased.Length);
            return copy;
        }

        void RebuildMultipliers()
        {
            for (var i = 0; i < rowMultipliers.Length; i++)
                rowMultipliers[i] = 1d;

            allRowsMultiplier = 1d;
            levelBonusAdd = 0f;

            var catalog = IdleUpgradeCatalog.Entries;
            for (var i = 0; i < purchased.Length && i < catalog.Length; i++)
            {
                if (!purchased[i])
                    continue;

                var entry = catalog[i];
                switch (entry.effectType)
                {
                    case IdleUpgradeEffectType.RowIncomeMultiplier:
                        var rowIndex = entry.rowNumber - 1;
                        if (rowIndex >= 0 && rowIndex < rowMultipliers.Length)
                            rowMultipliers[rowIndex] *= entry.incomeMultiplier;
                        break;
                    case IdleUpgradeEffectType.AllRowsIncomeMultiplier:
                        allRowsMultiplier *= entry.incomeMultiplier;
                        break;
                    case IdleUpgradeEffectType.LevelBonusPerLevel:
                        levelBonusAdd += entry.levelBonusAdd;
                        break;
                }
            }
        }
    }
}
