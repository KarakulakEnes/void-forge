using System;
using System.Collections;
using IdleGame.Core;
using UnityEngine;

namespace IdleGame.Battle
{
    public class SpecialBossManager : MonoBehaviour
    {
        public static SpecialBossManager Instance { get; private set; }

        public const float SimulatedAdWatchSeconds = 10f;

        public event Action OnStateChanged;

        public bool IsWatchingAd { get; private set; }
        public float WatchSecondsRemaining { get; private set; }
        public SpecialBossType? AdWatchTarget { get; private set; }

        [SerializeField] int itemBossLevel = 1;
        [SerializeField] int petBossLevel = 1;
        [SerializeField] int immortalFightsToday;
        [SerializeField] int immortalAdWatchesToday;
        [SerializeField] int itemFightsToday;
        [SerializeField] int itemAdWatchesToday;
        [SerializeField] int petFightsToday;
        [SerializeField] int petAdWatchesToday;

        long lastLocalDateTicks;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            RefreshDailyReset();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public int GetBossLevel(SpecialBossType type) => type switch
        {
            SpecialBossType.ItemCard => itemBossLevel,
            SpecialBossType.PetCard => petBossLevel,
            _ => 1
        };

        public bool IsBossUnlocked(SpecialBossType type)
        {
            if (type == SpecialBossType.Immortal)
                return true;

            if (CampaignManager.Instance == null)
                return false;

            return CampaignManager.Instance.HighestClearedStage >= SpecialBossCatalog.GetUnlockCampaignStage(type);
        }

        public string GetLockReason(SpecialBossType type)
        {
            if (IsBossUnlocked(type))
                return null;

            var stage = SpecialBossCatalog.GetUnlockCampaignStage(type);
            return $"Kampanya aşama {stage} sonrası açılır.";
        }

        public int GetFightsToday(SpecialBossType type)
        {
            RefreshDailyReset();
            return type switch
            {
                SpecialBossType.Immortal => immortalFightsToday,
                SpecialBossType.ItemCard => itemFightsToday,
                SpecialBossType.PetCard => petFightsToday,
                _ => 0
            };
        }

        public int GetAdWatchesToday(SpecialBossType type)
        {
            RefreshDailyReset();
            return type switch
            {
                SpecialBossType.Immortal => immortalAdWatchesToday,
                SpecialBossType.ItemCard => itemAdWatchesToday,
                SpecialBossType.PetCard => petAdWatchesToday,
                _ => 0
            };
        }

        public int GetRemainingAttempts(SpecialBossType type) =>
            SpecialBossEconomy.GetRemainingAttempts(GetFightsToday(type), GetAdWatchesToday(type));

        public bool CanStartFight(SpecialBossType type) =>
            IsBossUnlocked(type) &&
            !IsWatchingAd &&
            GetRemainingAttempts(type) > 0 &&
            (SpecialBossBattleManager.Instance == null || !SpecialBossBattleManager.Instance.IsRunning);

        public bool CanWatchAdForAttempt(SpecialBossType type) =>
            IsBossUnlocked(type) &&
            !IsWatchingAd &&
            SpecialBossEconomy.CanWatchAdForAttempt(GetFightsToday(type), GetAdWatchesToday(type));

        public bool TryConsumeAttempt(SpecialBossType type)
        {
            RefreshDailyReset();
            if (GetRemainingAttempts(type) <= 0)
                return false;

            switch (type)
            {
                case SpecialBossType.Immortal:
                    immortalFightsToday++;
                    break;
                case SpecialBossType.ItemCard:
                    itemFightsToday++;
                    break;
                case SpecialBossType.PetCard:
                    petFightsToday++;
                    break;
                default:
                    return false;
            }

            NotifyChanged();
            IdleGameSaveManager.Instance?.SaveToDisk();
            return true;
        }

        public bool TryStartWatchAd(SpecialBossType type)
        {
            if (!CanWatchAdForAttempt(type))
                return false;

            StartCoroutine(WatchAdRoutine(type));
            return true;
        }

        IEnumerator WatchAdRoutine(SpecialBossType type)
        {
            IsWatchingAd = true;
            AdWatchTarget = type;
            WatchSecondsRemaining = SimulatedAdWatchSeconds;
            NotifyChanged();

            while (WatchSecondsRemaining > 0f)
            {
                WatchSecondsRemaining -= Time.unscaledDeltaTime;
                if (WatchSecondsRemaining < 0f)
                    WatchSecondsRemaining = 0f;
                yield return null;
            }

            switch (type)
            {
                case SpecialBossType.Immortal:
                    immortalAdWatchesToday++;
                    break;
                case SpecialBossType.ItemCard:
                    itemAdWatchesToday++;
                    break;
                case SpecialBossType.PetCard:
                    petAdWatchesToday++;
                    break;
            }

            IsWatchingAd = false;
            AdWatchTarget = null;
            WatchSecondsRemaining = 0f;
            NotifyChanged();
            IdleGameSaveManager.Instance?.SaveToDisk();
        }

        public void OnItemBossVictory()
        {
            itemBossLevel++;
            NotifyChanged();
            IdleGameSaveManager.Instance?.SaveToDisk();
        }

        public void OnPetBossVictory()
        {
            petBossLevel++;
            NotifyChanged();
            IdleGameSaveManager.Instance?.SaveToDisk();
        }

        public void ApplySave(SpecialBossSaveData data)
        {
            if (data == null)
            {
                ResetProgress();
                return;
            }

            itemBossLevel = Math.Max(1, data.itemBossLevel);
            petBossLevel = Math.Max(1, data.petBossLevel);
            immortalFightsToday = Math.Max(0, data.immortalFightsToday);
            immortalAdWatchesToday = Math.Max(0, data.immortalAdWatchesToday);
            itemFightsToday = Math.Max(0, data.itemFightsToday);
            itemAdWatchesToday = Math.Max(0, data.itemAdWatchesToday);
            petFightsToday = Math.Max(0, data.petFightsToday);
            petAdWatchesToday = Math.Max(0, data.petAdWatchesToday);
            lastLocalDateTicks = data.lastLocalDateTicks > 0 ? data.lastLocalDateTicks : DateTime.Now.Date.Ticks;
            RefreshDailyReset();
            NotifyChanged();
        }

        public SpecialBossSaveData CaptureSave()
        {
            RefreshDailyReset();
            return new SpecialBossSaveData
            {
                itemBossLevel = itemBossLevel,
                petBossLevel = petBossLevel,
                immortalFightsToday = immortalFightsToday,
                immortalAdWatchesToday = immortalAdWatchesToday,
                itemFightsToday = itemFightsToday,
                itemAdWatchesToday = itemAdWatchesToday,
                petFightsToday = petFightsToday,
                petAdWatchesToday = petAdWatchesToday,
                lastLocalDateTicks = lastLocalDateTicks
            };
        }

        public void ResetProgress()
        {
            itemBossLevel = 1;
            petBossLevel = 1;
            immortalFightsToday = 0;
            immortalAdWatchesToday = 0;
            itemFightsToday = 0;
            itemAdWatchesToday = 0;
            petFightsToday = 0;
            petAdWatchesToday = 0;
            lastLocalDateTicks = DateTime.Now.Date.Ticks;
            NotifyChanged();
        }

        void RefreshDailyReset()
        {
            var today = DateTime.Now.Date.Ticks;
            if (lastLocalDateTicks == today)
                return;

            immortalFightsToday = 0;
            immortalAdWatchesToday = 0;
            itemFightsToday = 0;
            itemAdWatchesToday = 0;
            petFightsToday = 0;
            petAdWatchesToday = 0;
            lastLocalDateTicks = today;
        }

        void NotifyChanged() => OnStateChanged?.Invoke();
    }
}
