using System;

namespace IdleGame.Army
{
    [Serializable]
    public struct ArmyItemInstance
    {
        public ArmyClassType classType;
        public ItemSlotType slot;
        public ItemRarity rarity;
        public int upgradeLevel;
        public double upgradeGoldInvested;

        public bool IsValid => upgradeLevel >= 1;

        public ArmyCombatStats GetStats() => ItemStatGenerator.Generate(this);

        public string GetDisplayName()
        {
            return ItemRarityCatalog.GetDisplayName(rarity) + " " +
                   ItemSlotTypeExtensions.GetDisplayName(slot);
        }
    }
}
