using System;

namespace IdleGame.Core
{
    [Serializable]
    public class PetSaveEntry
    {
        public int petType;
        public bool owned;
        public int level;
        public int stars;
        public int shards;
    }

    [Serializable]
    public class PetSaveData
    {
        public int equippedPetType = -1;
        public int petChestTotalOpens;
        public PetSaveEntry[] pets;
    }
}
