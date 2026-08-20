using System;
using IdleGame.Core;
using IdleGame.Pets;
using UnityEngine;

namespace IdleGame.Army
{
    public class ArmyRosterManager : MonoBehaviour
    {
        public static ArmyRosterManager Instance { get; private set; }

        readonly int[] classLevels = { 1, 1, 1, 1 };

        public event Action OnRosterChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            NotifyRosterChanged();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void NotifyRosterChanged()
        {
            OnRosterChanged?.Invoke();
        }

        public int GetClassLevel(ArmyClassType type) => classLevels[(int)type];

        public bool IsMaxLevel(ArmyClassType type) => GetClassLevel(type) >= ArmyClassLevelEconomy.MaxLevel;

        public double GetUpgradeCost(ArmyClassType type) =>
            GetUpgradeCost(type, 1);

        public double GetUpgradeCost(ArmyClassType type, int upgradeCount)
        {
            var count = ArmyUpgradeBatchEconomy.ClampUpgradeCount(
                upgradeCount,
                GetClassLevel(type),
                ArmyClassLevelEconomy.MaxLevel);
            if (count <= 0)
                return 0;

            return ArmyUpgradeBatchEconomy.GetClassBulkUpgradeCost(type, GetClassLevel(type), count);
        }

        public bool CanAffordUpgrade(ArmyClassType type) =>
            CanAffordUpgrade(type, 1);

        public bool CanAffordUpgrade(ArmyClassType type, int upgradeCount)
        {
            if (IsMaxLevel(type))
                return false;

            var cost = GetUpgradeCost(type, upgradeCount);
            if (cost <= 0)
                return false;

            return CurrencyManager.Instance != null &&
                   CurrencyManager.Instance.Money >= cost;
        }

        public bool TryUpgradeClass(ArmyClassType type) =>
            TryUpgradeClass(type, 1);

        public bool TryUpgradeClass(ArmyClassType type, int upgradeCount)
        {
            if (IsMaxLevel(type))
                return false;

            var level = GetClassLevel(type);
            var count = ArmyUpgradeBatchEconomy.ClampUpgradeCount(
                upgradeCount,
                level,
                ArmyClassLevelEconomy.MaxLevel);
            if (count <= 0)
                return false;

            var cost = ArmyUpgradeBatchEconomy.GetClassBulkUpgradeCost(type, level, count);
            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(cost))
                return false;

            classLevels[(int)type] += count;
            NotifyRosterChanged();
            IdleGameSaveManager.Instance?.SaveToDisk();
            return true;
        }

        public ArmyCombatStats GetClassStats(ArmyClassType type)
        {
            var stats = ArmyClassStatsDatabase.GetBaseStats(type, GetClassLevel(type));
            if (ArmyEquipmentManager.Instance != null)
                stats += ArmyEquipmentManager.Instance.GetEquipmentStats(type);
            return stats;
        }

        public ArmyCombatStats GetTotalArmyStats()
        {
            var total = new ArmyCombatStats();
            for (var i = 0; i < ArmyClassCatalog.ClassCount; i++)
                total += GetClassStats((ArmyClassType)i);

            if (PetManager.Instance != null)
            {
                total += PetManager.Instance.GetEquippedPetBaseStats();
                PetManager.Instance.ApplyPetPercentBonuses(ref total);
            }

            total = total.WithSupportStatBonusApplied();
            return ArmyCombatBalance.NormalizeForCombat(total);
        }

        public double GetArmyPower() => GetTotalArmyStats().ComputePowerRating();

        public int[] CaptureClassLevels()
        {
            var copy = new int[classLevels.Length];
            Array.Copy(classLevels, copy, classLevels.Length);
            return copy;
        }

        public void ApplyClassLevelsSave(int[] levels)
        {
            if (levels == null)
                return;

            var changed = false;
            for (var i = 0; i < classLevels.Length && i < levels.Length; i++)
            {
                var level = Math.Max(1, levels[i]);
                if (classLevels[i] == level)
                    continue;

                classLevels[i] = level;
                changed = true;
            }

            if (changed)
                NotifyRosterChanged();
        }

        public void ResetAllClassLevels()
        {
            var changed = false;
            for (var i = 0; i < classLevels.Length; i++)
            {
                if (classLevels[i] == 1)
                    continue;

                classLevels[i] = 1;
                changed = true;
            }

            if (changed)
                NotifyRosterChanged();
        }
    }
}
