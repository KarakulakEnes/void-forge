using System;
using IdleGame.Core;
using UnityEngine;

namespace IdleGame.Army
{
    public enum ChestDropOutcome
    {
        EquippedEmpty,
        AutoSoldWorseOrEqual,
        PendingBetter
    }

    public struct ChestOpenBatchResult
    {
        public int openedCount;
        public int autoSoldCount;
        public int equippedCount;
        public double autoSellGold;
        public ArmyItemInstance lastRolled;
        public bool stoppedForReplace;
    }

    public class ArmyEquipmentManager : MonoBehaviour
    {
        public static readonly int[] BulkOpenCounts = { 3, 5, 10, 20 };
        public static ArmyEquipmentManager Instance { get; private set; }

        public const int SlotCount = ItemSlotTypeExtensions.Count;
        public const int ClassCount = ArmyClassCatalog.ClassCount;

        readonly ArmyItemInstance[] equipped = new ArmyItemInstance[ClassCount * SlotCount];
        ArmyItemInstance pendingNewItem;
        ArmyItemInstance pendingOldItem;
        bool hasPendingReplace;

        public int ChestLevel { get; private set; }
        public bool HasPendingReplace => hasPendingReplace;
        public ArmyItemInstance PendingNewItem => pendingNewItem;
        public ArmyItemInstance PendingOldItem => pendingOldItem;

        public event Action OnEquipmentChanged;
        public event Action OnChestChanged;
        public event Action OnPendingReplace;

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

        static int Index(ArmyClassType classType, ItemSlotType slot) =>
            (int)classType * SlotCount + (int)slot;

        public bool HasEquipped(ArmyClassType classType, ItemSlotType slot) =>
            equipped[Index(classType, slot)].IsValid;

        public ArmyItemInstance GetEquipped(ArmyClassType classType, ItemSlotType slot) =>
            equipped[Index(classType, slot)];

        public ArmyCombatStats GetEquipmentStats(ArmyClassType classType)
        {
            var total = new ArmyCombatStats();
            for (var s = 0; s < SlotCount; s++)
            {
                var item = equipped[Index(classType, (ItemSlotType)s)];
                if (item.IsValid)
                    total += item.GetStats();
            }

            return total;
        }

        public int GetChestOpenItemCardCost() => CardCurrencyEconomy.ChestOpenItemCardCost;

        public double GetChestUpgradeCost() => ArmyItemEconomy.GetChestUpgradeCost(ChestLevel);

        public bool CanAffordOpen(int count = 1)
        {
            if (hasPendingReplace || count < 1)
                return false;

            return CardCurrencyManager.Instance != null &&
                   CardCurrencyManager.Instance.ItemCards >= count * GetChestOpenItemCardCost();
        }

        public bool CanAffordChestUpgrade() =>
            CurrencyManager.Instance != null &&
            CurrencyManager.Instance.Money >= GetChestUpgradeCost();

        public bool CanAffordItemUpgrade(ArmyClassType classType, ItemSlotType slot) =>
            CanAffordItemUpgrade(classType, slot, 1);

        public bool CanAffordItemUpgrade(ArmyClassType classType, ItemSlotType slot, int upgradeCount)
        {
            var item = GetEquipped(classType, slot);
            if (!item.IsValid || upgradeCount < 1)
                return false;

            var cost = ArmyUpgradeBatchEconomy.GetItemBulkUpgradeCost(item, upgradeCount);
            return CurrencyManager.Instance != null &&
                   CurrencyManager.Instance.Money >= cost;
        }

        public double GetItemUpgradeCost(ArmyClassType classType, ItemSlotType slot, int upgradeCount)
        {
            var item = GetEquipped(classType, slot);
            if (!item.IsValid || upgradeCount < 1)
                return 0;

            return ArmyUpgradeBatchEconomy.GetItemBulkUpgradeCost(item, upgradeCount);
        }

        public bool TryOpenChest(out ArmyItemInstance rolledItem)
        {
            rolledItem = default;
            if (!TryOpenChests(1, out var result))
                return false;

            rolledItem = result.lastRolled;
            return true;
        }

        public bool TryOpenChests(int count, out ChestOpenBatchResult result)
        {
            result = default;
            if (count < 1 || hasPendingReplace)
                return false;

            var cardCost = GetChestOpenItemCardCost();
            if (CardCurrencyManager.Instance == null ||
                CardCurrencyManager.Instance.ItemCards < count * cardCost)
                return false;

            var equipmentChanged = false;

            for (var i = 0; i < count; i++)
            {
                if (hasPendingReplace)
                    break;

                if (!CardCurrencyManager.Instance.TrySpendItemCards(cardCost))
                    break;

                result.openedCount++;
                var item = RollNewItem();
                result.lastRolled = item;

                var outcome = HandleDroppedItem(item, out var soldGold);
                switch (outcome)
                {
                    case ChestDropOutcome.EquippedEmpty:
                        result.equippedCount++;
                        equipmentChanged = true;
                        break;
                    case ChestDropOutcome.AutoSoldWorseOrEqual:
                        result.autoSoldCount++;
                        result.autoSellGold += soldGold;
                        break;
                    case ChestDropOutcome.PendingBetter:
                        result.stoppedForReplace = true;
                        OnPendingReplace?.Invoke();
                        goto finish;
                }
            }

            finish:
            if (result.openedCount <= 0)
                return false;

            if (equipmentChanged)
                OnEquipmentChanged?.Invoke();

            OnChestChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
            return true;
        }

        public bool TryUpgradeChest()
        {
            var cost = GetChestUpgradeCost();
            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(cost))
                return false;

            ChestLevel++;
            OnChestChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
            return true;
        }

        public bool TryUpgradeEquippedItem(ArmyClassType classType, ItemSlotType slot) =>
            TryUpgradeEquippedItem(classType, slot, 1);

        public bool TryUpgradeEquippedItem(ArmyClassType classType, ItemSlotType slot, int upgradeCount)
        {
            var index = Index(classType, slot);
            var item = equipped[index];
            if (!item.IsValid || upgradeCount < 1)
                return false;

            var cost = ArmyUpgradeBatchEconomy.GetItemBulkUpgradeCost(item, upgradeCount);
            if (cost <= 0 || CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(cost))
                return false;

            var level = Math.Max(1, item.upgradeLevel);
            for (var i = 0; i < upgradeCount; i++)
            {
                var stepCost = ArmyItemEconomy.GetItemUpgradeCost(item);
                item.upgradeGoldInvested += stepCost;
                item.upgradeLevel = level + 1;
                level = item.upgradeLevel;
            }

            equipped[index] = item;
            OnEquipmentChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
            return true;
        }

        ArmyItemInstance RollNewItem()
        {
            var classType = (ArmyClassType)UnityEngine.Random.Range(0, ClassCount);
            var slot = (ItemSlotType)UnityEngine.Random.Range(0, SlotCount);
            var rarity = ChestRarityTable.RollRarity(ChestLevel);

            return new ArmyItemInstance
            {
                classType = classType,
                slot = slot,
                rarity = rarity,
                upgradeLevel = 1,
                upgradeGoldInvested = 0d
            };
        }

        ChestDropOutcome HandleDroppedItem(ArmyItemInstance item, out double sellGold)
        {
            sellGold = 0d;
            var index = Index(item.classType, item.slot);
            var current = equipped[index];

            if (!current.IsValid)
            {
                equipped[index] = item;
                return ChestDropOutcome.EquippedEmpty;
            }

            if ((int)item.rarity <= (int)current.rarity)
            {
                sellGold = ArmyItemEconomy.GetSellValue(item);
                SellItem(item, includeUpgradeRefund: false);
                return ChestDropOutcome.AutoSoldWorseOrEqual;
            }

            pendingNewItem = item;
            pendingOldItem = current;
            hasPendingReplace = true;
            return ChestDropOutcome.PendingBetter;
        }

        public void AcceptPendingReplace()
        {
            if (!hasPendingReplace)
                return;

            var index = Index(pendingNewItem.classType, pendingNewItem.slot);
            SellItem(pendingOldItem, includeUpgradeRefund: true);
            equipped[index] = pendingNewItem;
            ClearPending();
            OnEquipmentChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
        }

        public void RejectPendingReplace()
        {
            if (!hasPendingReplace)
                return;

            SellItem(pendingNewItem, includeUpgradeRefund: false);
            ClearPending();
            OnEquipmentChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
        }

        void ClearPending()
        {
            pendingNewItem = default;
            pendingOldItem = default;
            hasPendingReplace = false;
        }

        void SellItem(ArmyItemInstance item, bool includeUpgradeRefund)
        {
            if (!item.IsValid)
                return;

            var value = ArmyItemEconomy.GetSellValue(item);
            if (includeUpgradeRefund)
                value += ArmyItemEconomy.GetReplaceRefund(item);

            CurrencyManager.Instance?.Add(value);
        }

        public ArmyEquippedItemSave[] CaptureEquippedSave()
        {
            var data = new ArmyEquippedItemSave[equipped.Length];
            for (var i = 0; i < equipped.Length; i++)
            {
                var item = equipped[i];
                data[i] = new ArmyEquippedItemSave
                {
                    equipped = item.IsValid,
                    rarity = (int)item.rarity,
                    upgradeLevel = item.upgradeLevel,
                    upgradeGoldInvested = item.upgradeGoldInvested
                };
            }

            return data;
        }

        public void ApplyEquippedSave(ArmyEquippedItemSave[] data)
        {
            if (data == null)
                return;

            var changed = false;
            for (var i = 0; i < equipped.Length && i < data.Length; i++)
            {
                var entry = data[i];
                var classType = (ArmyClassType)(i / SlotCount);
                var slot = (ItemSlotType)(i % SlotCount);

                ArmyItemInstance next = default;
                if (entry.equipped && entry.upgradeLevel >= 1)
                {
                    var rarity = (ItemRarity)Math.Max(0, Math.Min(ItemRarityCatalog.Count - 1, entry.rarity));
                    next = new ArmyItemInstance
                    {
                        classType = classType,
                        slot = slot,
                        rarity = rarity,
                        upgradeLevel = Math.Max(1, entry.upgradeLevel),
                        upgradeGoldInvested = Math.Max(0d, entry.upgradeGoldInvested)
                    };
                }

                if (EquippedEquals(equipped[i], next))
                    continue;

                equipped[i] = next;
                changed = true;
            }

            ClearPending();
            if (changed)
                OnEquipmentChanged?.Invoke();
        }

        public void ApplyChestLevelSave(int level)
        {
            var next = Math.Max(0, level);
            if (ChestLevel == next)
                return;

            ChestLevel = next;
            OnChestChanged?.Invoke();
        }

        public void ResetAllEquipment()
        {
            var changed = false;
            for (var i = 0; i < equipped.Length; i++)
            {
                if (!equipped[i].IsValid)
                    continue;

                equipped[i] = default;
                changed = true;
            }

            ClearPending();
            ChestLevel = 0;

            if (changed)
                OnEquipmentChanged?.Invoke();

            OnChestChanged?.Invoke();
        }

        static bool EquippedEquals(ArmyItemInstance a, ArmyItemInstance b)
        {
            return a.classType == b.classType &&
                   a.slot == b.slot &&
                   a.rarity == b.rarity &&
                   a.upgradeLevel == b.upgradeLevel &&
                   Math.Abs(a.upgradeGoldInvested - b.upgradeGoldInvested) < 0.001d;
        }
    }
}
