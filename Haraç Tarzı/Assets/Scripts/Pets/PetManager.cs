using System;
using IdleGame.Army;
using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;

namespace IdleGame.Pets
{
    public class PetManager : MonoBehaviour
    {
        public static PetManager Instance { get; private set; }

        [SerializeField] int equippedPetType = -1;
        [SerializeField] int petChestTotalOpens;
        [SerializeField] PetInstance[] pets = new PetInstance[PetCatalog.Count];

        public event Action OnPetsChanged;

        public int EquippedPetType => equippedPetType;
        public int PetChestTotalOpens => petChestTotalOpens;
        public bool HasEquippedPet =>
            equippedPetType >= 0 && equippedPetType < PetCatalog.Count && pets[equippedPetType].owned;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            EnsurePetArray();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool IsFeatureUnlocked()
        {
            if (CampaignManager.Instance == null)
                return false;

            return CampaignManager.Instance.HighestClearedStage >= PetCatalog.UnlockCampaignStage;
        }

        public string GetLockReason()
        {
            if (IsFeatureUnlocked())
                return null;

            return $"Petler aşama {PetCatalog.UnlockCampaignStage} sonrası açılır (3. boss).";
        }

        public PetInstance GetPet(PetType type) => pets[(int)type];

        public int GetPetChestOpenPetCardCost() =>
            CardCurrencyEconomy.GetPetChestOpenPetCardCost(petChestTotalOpens);

        public bool CanAffordPetChest() =>
            CardCurrencyManager.Instance != null &&
            CardCurrencyManager.Instance.PetCards >= GetPetChestOpenPetCardCost();

        public bool TryOpenPetChest(out PetChestRollResult result)
        {
            result = default;
            if (!IsFeatureUnlocked())
                return false;

            var cost = GetPetChestOpenPetCardCost();
            if (CardCurrencyManager.Instance == null || !CardCurrencyManager.Instance.TrySpendPetCards(cost))
                return false;

            petChestTotalOpens++;
            result = RollPetChest();
            NotifyChanged();
            return true;
        }

        PetChestRollResult RollPetChest()
        {
            var unowned = new System.Collections.Generic.List<int>();
            for (var i = 0; i < PetCatalog.Count; i++)
            {
                if (!pets[i].owned)
                    unowned.Add(i);
            }

            if (unowned.Count > 0)
            {
                var pick = unowned[UnityEngine.Random.Range(0, unowned.Count)];
                var pet = pets[pick];
                pet.petType = pick;
                pet.owned = true;
                pet.level = 1;
                pet.stars = 1;
                pets[pick] = pet;

                if (equippedPetType < 0)
                    equippedPetType = pick;

                return new PetChestRollResult
                {
                    isNewPet = true,
                    petType = pick,
                    shardsGained = 0
                };
            }

            var ownedIndex = PickOwnedPetForShards();
            var shardPet = pets[ownedIndex];
            const int shards = 1;
            shardPet.shards += shards;
            pets[ownedIndex] = shardPet;

            return new PetChestRollResult
            {
                isNewPet = false,
                petType = ownedIndex,
                shardsGained = shards
            };
        }

        int PickOwnedPetForShards()
        {
            if (equippedPetType >= 0 && equippedPetType < PetCatalog.Count && pets[equippedPetType].owned &&
                UnityEngine.Random.value < 0.55f)
                return equippedPetType;

            var owned = new System.Collections.Generic.List<int>();
            for (var i = 0; i < PetCatalog.Count; i++)
            {
                if (pets[i].owned)
                    owned.Add(i);
            }

            return owned[UnityEngine.Random.Range(0, owned.Count)];
        }

        public bool TryEquip(PetType type)
        {
            var index = (int)type;
            if (index < 0 || index >= PetCatalog.Count)
                return false;

            var pet = pets[index];
            if (!pet.owned)
                return false;

            if (pet.stars < 1)
                pet.stars = 1;
            if (pet.level < 1)
                pet.level = 1;
            pet.petType = index;
            pets[index] = pet;

            equippedPetType = index;
            NotifyChanged();
            return true;
        }

        public bool TryGetActivePetBuffDescription(out string description)
        {
            description = null;
            if (!HasEquippedPet)
                return false;

            var type = (PetType)equippedPetType;
            var pet = pets[equippedPetType];
            var def = PetCatalog.Get(type);
            var strength = PetCatalog.GetSpecialStrength(type, Math.Max(1, pet.stars));
            description = def.displayName + " · " + FormatBuff(def.buffType, strength);
            return true;
        }

        static string FormatBuff(PetBuffType buff, float value)
        {
            var pct = (value * 100f).ToString("0.#") + "%";
            return buff switch
            {
                PetBuffType.Combo => "Kombo " + pct,
                PetBuffType.Dodge => "Kaçınma " + pct,
                PetBuffType.HealthPercent => "Can +" + pct,
                PetBuffType.DpsPercent => "DPS +" + pct,
                PetBuffType.ArmorPercent => "Zırh +" + pct,
                _ => pct
            };
        }

        public bool TryUpgradeLevel(PetType type)
        {
            var index = (int)type;
            var pet = pets[index];
            if (!pet.owned || pet.IsMaxLevel)
                return false;

            var cost = PetEconomy.GetLevelUpgradeCost(type, pet.level);
            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(cost))
                return false;

            pet.level++;
            pets[index] = pet;
            NotifyChanged();
            return true;
        }

        public bool TryUpgradeStar(PetType type)
        {
            var index = (int)type;
            var pet = pets[index];
            if (!pet.owned || pet.IsMaxStars)
                return false;

            var required = PetEconomy.GetShardsRequiredForNextStar(pet.stars);
            if (required <= 0 || pet.shards < required)
                return false;

            pet.shards -= required;
            pet.stars++;
            pets[index] = pet;
            NotifyChanged();
            return true;
        }

        void NotifyChanged()
        {
            OnPetsChanged?.Invoke();
            ArmyRosterManager.Instance?.NotifyRosterChanged();
            IdleGameSaveManager.Instance?.SaveToDisk();
        }

        public ArmyCombatStats GetEquippedPetBaseStats()
        {
            if (equippedPetType < 0 || equippedPetType >= PetCatalog.Count)
                return default;

            var pet = pets[equippedPetType];
            if (!pet.owned || pet.level < 1)
                return default;

            return PetEconomy.GetBaseStatsForLevel(pet.level);
        }

        public PetCombatModifiers GetEquippedPetModifiers()
        {
            if (equippedPetType < 0 || equippedPetType >= PetCatalog.Count)
                return PetCombatModifiers.None;

            var pet = pets[equippedPetType];
            if (!pet.owned || pet.stars < 1)
                return PetCombatModifiers.None;

            var def = PetCatalog.Get(pet.Type);
            var strength = PetCatalog.GetSpecialStrength(pet.Type, pet.stars);
            var mods = PetCombatModifiers.None;

            switch (def.buffType)
            {
                case PetBuffType.Combo:
                    mods.comboChance = strength;
                    break;
                case PetBuffType.Dodge:
                    mods.dodgeChance = strength;
                    break;
                case PetBuffType.HealthPercent:
                    mods.healthPercent = strength;
                    break;
                case PetBuffType.DpsPercent:
                    mods.dpsPercent = strength;
                    break;
                case PetBuffType.ArmorPercent:
                    mods.armorPercent = strength;
                    break;
            }

            return mods;
        }

        public void ApplyPetPercentBonuses(ref ArmyCombatStats stats)
        {
            var mods = GetEquippedPetModifiers();
            if (mods.healthPercent > 0f)
                stats.health *= 1d + mods.healthPercent;
            if (mods.dpsPercent > 0f)
                stats.dps *= 1d + mods.dpsPercent;
            if (mods.armorPercent > 0f)
                stats.armor *= 1d + mods.armorPercent;
        }

        public PetSaveData CaptureSave()
        {
            EnsurePetArray();
            var save = new PetSaveData
            {
                equippedPetType = equippedPetType,
                petChestTotalOpens = petChestTotalOpens,
                pets = new PetSaveEntry[PetCatalog.Count]
            };

            for (var i = 0; i < PetCatalog.Count; i++)
            {
                save.pets[i] = new PetSaveEntry
                {
                    petType = i,
                    owned = pets[i].owned,
                    level = pets[i].level,
                    stars = pets[i].stars,
                    shards = pets[i].shards
                };
            }

            return save;
        }

        public void ApplySave(PetSaveData save)
        {
            EnsurePetArray();
            equippedPetType = save != null ? save.equippedPetType : -1;
            petChestTotalOpens = save != null ? Math.Max(0, save.petChestTotalOpens) : 0;

            if (save?.pets != null)
            {
                for (var i = 0; i < PetCatalog.Count && i < save.pets.Length; i++)
                {
                    var entry = save.pets[i];
                    var level = Math.Max(0, entry.level);
                    var stars = Math.Max(0, entry.stars);
                    if (entry.owned)
                    {
                        level = Math.Max(1, level);
                        stars = Math.Max(1, stars);
                    }

                    pets[i] = new PetInstance
                    {
                        petType = i,
                        owned = entry.owned,
                        level = level,
                        stars = stars,
                        shards = Math.Max(0, entry.shards)
                    };
                }
            }
            else
            {
                for (var i = 0; i < PetCatalog.Count; i++)
                    pets[i] = PetInstance.CreateEmpty((PetType)i);
                equippedPetType = -1;
            }

            ValidateEquippedPet();
            NotifyChanged();
        }

        void ValidateEquippedPet()
        {
            if (equippedPetType >= 0 && equippedPetType < PetCatalog.Count && pets[equippedPetType].owned)
                return;

            equippedPetType = -1;
            for (var i = 0; i < PetCatalog.Count; i++)
            {
                if (!pets[i].owned)
                    continue;

                equippedPetType = i;
                return;
            }
        }

        public void ResetAllPets()
        {
            EnsurePetArray();
            equippedPetType = -1;
            petChestTotalOpens = 0;
            for (var i = 0; i < PetCatalog.Count; i++)
                pets[i] = PetInstance.CreateEmpty((PetType)i);

            NotifyChanged();
        }

        void EnsurePetArray()
        {
            if (pets != null && pets.Length == PetCatalog.Count)
                return;

            var next = new PetInstance[PetCatalog.Count];
            for (var i = 0; i < PetCatalog.Count; i++)
            {
                if (pets != null && i < pets.Length)
                    next[i] = pets[i];
                else
                    next[i] = PetInstance.CreateEmpty((PetType)i);
            }

            pets = next;
        }
    }

    public struct PetChestRollResult
    {
        public bool isNewPet;
        public int petType;
        public int shardsGained;
    }
}
