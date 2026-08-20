using System;

namespace IdleGame.Pets
{
    [Serializable]
    public struct PetInstance
    {
        public int petType;
        public bool owned;
        public int level;
        public int stars;
        public int shards;

        public PetType Type => (PetType)Math.Max(0, Math.Min(PetCatalog.Count - 1, petType));
        public bool IsOwned => owned;
        public bool IsMaxStars => stars >= PetCatalog.MaxStars;
        public bool IsMaxLevel => level >= PetEconomy.MaxLevel;

        public static PetInstance CreateEmpty(PetType type) => new()
        {
            petType = (int)type,
            owned = false,
            level = 0,
            stars = 0,
            shards = 0
        };
    }
}
