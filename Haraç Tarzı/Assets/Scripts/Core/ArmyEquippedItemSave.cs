using System;

namespace IdleGame.Core
{
    [Serializable]
    public struct ArmyEquippedItemSave
    {
        public bool equipped;
        public int rarity;
        public int upgradeLevel;
        public double upgradeGoldInvested;
    }
}
