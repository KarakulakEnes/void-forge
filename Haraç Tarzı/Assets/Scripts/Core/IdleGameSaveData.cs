using System;

namespace IdleGame.Core
{
    [Serializable]
    public class IdleRowSaveData
    {
        public int rowNumber;
        public int level;
        public float progress;
        public bool isWorking;
    }

    [Serializable]
    public class IdleGameSaveData
    {
        public const int RowCount = 10;
        public const int SaveVersion = 13;
        public const int EquippedItemCount = ArmyClassCount * 6;
        public const int UpgradeCount = 95;
        public const int ArmyClassCount = 4;

        public static int DefaultLevelForRow(int rowNumber) => rowNumber <= 1 ? 1 : 0;

        public int version = SaveVersion;
        public long lastUtcTicks;
        public double money;
        public int itemCards;
        public int petCards;
        public double lifetimeXp;
        public int playerLevel = 1;

        // Save v12 ve öncesi (migrasyon)
        public double lifetimeGoldEarned;
        public double goldSinceLastRebirth;
        public int rebirthPoints;
        public bool[] automatedRows = new bool[RowCount];
        public bool[] purchasedUpgrades = new bool[UpgradeCount];
        public int[] armyClassLevels = new int[ArmyClassCount];
        public int chestLevel;
        public int campaignHighestCleared;
        public int campaignSelectedStage = 1;
        public int battleLives = 5;
        public int battleEnergy = 10;
        public long battleNextLifeRegenUtcTicks;
        public long battleLastEnergyLocalDateTicks;
        public PetSaveData petSave;
        public SpecialBossSaveData specialBossSave;
        public int adRewardUsesToday;
        public long adRewardLastLocalDateTicks;
        public ArmyEquippedItemSave[] equippedItems = new ArmyEquippedItemSave[EquippedItemCount];
        public IdleRowSaveData[] rows = new IdleRowSaveData[RowCount];

        public static IdleGameSaveData CreateEmpty()
        {
            var data = new IdleGameSaveData();
            for (var i = 0; i < RowCount; i++)
            {
                data.automatedRows[i] = false;
                data.rows[i] = new IdleRowSaveData
                {
                    rowNumber = i + 1,
                    level = DefaultLevelForRow(i + 1),
                    progress = 0f,
                    isWorking = false
                };
            }

            if (data.purchasedUpgrades == null || data.purchasedUpgrades.Length != UpgradeCount)
                data.purchasedUpgrades = new bool[UpgradeCount];

            if (data.armyClassLevels == null || data.armyClassLevels.Length != ArmyClassCount)
            {
                data.armyClassLevels = new int[ArmyClassCount];
                for (var i = 0; i < ArmyClassCount; i++)
                    data.armyClassLevels[i] = 1;
            }

            if (data.equippedItems == null || data.equippedItems.Length != EquippedItemCount)
                data.equippedItems = new ArmyEquippedItemSave[EquippedItemCount];

            data.battleLives = 5;
            data.battleEnergy = 10;
            data.battleLastEnergyLocalDateTicks = DateTime.Now.Date.Ticks;

            return data;
        }
    }
}
