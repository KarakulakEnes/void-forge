using System;
using IdleGame.Core;
using UnityEngine;

namespace IdleGame.Battle
{
    /// <summary>
    /// Can: her savaş için gerekli; yenilgide 1 düşer, 10 dk'da 1 dolar (max 5).
    /// Enerji: yalnızca geçmiş (temizlenmiş) aşamalarda harcanır; her gece 00:00'da 10'a dolar.
    /// </summary>
    public class BattleResourcesManager : MonoBehaviour
    {
        public const int MaxLives = 5;
        public const int MaxEnergy = 10;
        public const int LifeRegenMinutes = 10;

        public static BattleResourcesManager Instance { get; private set; }

        public static readonly long LifeRegenTicks = TimeSpan.TicksPerMinute * LifeRegenMinutes;

        public event Action OnResourcesChanged;

        public int Lives => lives;
        public int Energy => energy;

        [SerializeField] int lives = MaxLives;
        [SerializeField] int energy = MaxEnergy;
        [SerializeField] long nextLifeRegenUtcTicks;
        [SerializeField] long lastEnergyLocalDateTicks;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            RefreshDailyEnergy();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void Update()
        {
            var changed = TickLifeRegen(DateTime.UtcNow.Ticks);
            changed |= RefreshDailyEnergy();
            if (changed)
                OnResourcesChanged?.Invoke();
        }

        public static bool RequiresEnergyForStage(int stage) =>
            CampaignManager.Instance != null && CampaignManager.Instance.IsClearedStage(stage);

        public bool CanStartBattle(int stage, out string blockReason)
        {
            TickLifeRegen(DateTime.UtcNow.Ticks);
            RefreshDailyEnergy();

            blockReason = null;

            if (lives <= 0)
            {
                blockReason = "Can kalmadı!" + FormatNextLifeSuffix();
                return false;
            }

            if (RequiresEnergyForStage(stage) && energy <= 0)
            {
                blockReason = "Enerji kalmadı! Gece 12'de yenilenir." + FormatMidnightSuffix();
                return false;
            }

            return true;
        }

        public bool TryBeginBattle(int stage)
        {
            if (!CanStartBattle(stage, out _))
                return false;

            if (RequiresEnergyForStage(stage))
            {
                energy--;
                OnResourcesChanged?.Invoke();
                IdleGameSaveManager.Instance?.SaveToDisk();
            }

            return true;
        }

        public void OnDefeat()
        {
            if (lives <= 0)
                return;

            var wasFull = lives >= MaxLives;
            lives--;

            if (lives < MaxLives && (wasFull || nextLifeRegenUtcTicks <= 0))
                nextLifeRegenUtcTicks = DateTime.UtcNow.Ticks + LifeRegenTicks;

            OnResourcesChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
        }

        public TimeSpan? GetTimeUntilNextLife()
        {
            if (lives >= MaxLives || nextLifeRegenUtcTicks <= 0)
                return null;

            var remaining = nextLifeRegenUtcTicks - DateTime.UtcNow.Ticks;
            if (remaining <= 0)
                return TimeSpan.Zero;

            return TimeSpan.FromTicks(remaining);
        }

        public TimeSpan GetTimeUntilMidnightLocal()
        {
            var tomorrow = DateTime.Now.Date.AddDays(1);
            var remaining = tomorrow - DateTime.Now;
            return remaining < TimeSpan.Zero ? TimeSpan.Zero : remaining;
        }

        public void ApplySave(int savedLives, int savedEnergy, long savedNextLifeUtc, long savedEnergyDateTicks)
        {
            lives = Mathf.Clamp(savedLives, 0, MaxLives);
            energy = Mathf.Clamp(savedEnergy, 0, MaxEnergy);
            nextLifeRegenUtcTicks = savedNextLifeUtc;
            lastEnergyLocalDateTicks = savedEnergyDateTicks > 0 ? savedEnergyDateTicks : DateTime.Now.Date.Ticks;

            RefreshDailyEnergy();
            TickLifeRegen(DateTime.UtcNow.Ticks);

            OnResourcesChanged?.Invoke();
        }

        public void CaptureSave(out int outLives, out int outEnergy, out long outNextLifeUtc, out long outEnergyDateTicks)
        {
            TickLifeRegen(DateTime.UtcNow.Ticks);
            RefreshDailyEnergy();

            outLives = lives;
            outEnergy = energy;
            outNextLifeUtc = nextLifeRegenUtcTicks;
            outEnergyDateTicks = lastEnergyLocalDateTicks;
        }

        public void ResetResources()
        {
            lives = MaxLives;
            energy = MaxEnergy;
            nextLifeRegenUtcTicks = 0;
            lastEnergyLocalDateTicks = DateTime.Now.Date.Ticks;
            OnResourcesChanged?.Invoke();
        }

        bool TickLifeRegen(long utcNowTicks)
        {
            if (lives >= MaxLives)
            {
                if (nextLifeRegenUtcTicks != 0)
                {
                    nextLifeRegenUtcTicks = 0;
                    return true;
                }

                return false;
            }

            if (nextLifeRegenUtcTicks <= 0)
                return false;

            var changed = false;
            while (lives < MaxLives && utcNowTicks >= nextLifeRegenUtcTicks)
            {
                lives++;
                changed = true;

                if (lives < MaxLives)
                    nextLifeRegenUtcTicks += LifeRegenTicks;
                else
                    nextLifeRegenUtcTicks = 0;
            }

            return changed;
        }

        bool RefreshDailyEnergy()
        {
            var todayTicks = DateTime.Now.Date.Ticks;
            if (lastEnergyLocalDateTicks == todayTicks)
                return false;

            energy = MaxEnergy;
            lastEnergyLocalDateTicks = todayTicks;
            return true;
        }

        string FormatNextLifeSuffix()
        {
            var wait = GetTimeUntilNextLife();
            if (wait == null)
                return string.Empty;

            return " Sonraki can: " + FormatShortDuration(wait.Value) + ".";
        }

        string FormatMidnightSuffix()
        {
            return " Yenileme: " + FormatShortDuration(GetTimeUntilMidnightLocal()) + ".";
        }

        public static string FormatShortDuration(TimeSpan span)
        {
            if (span.TotalSeconds < 1d)
                return "0 sn";

            if (span.TotalHours >= 1d)
                return $"{(int)span.TotalHours} sa {(int)span.Minutes} dk";

            if (span.TotalMinutes >= 1d)
                return $"{(int)span.TotalMinutes} dk {(int)span.Seconds} sn";

            return $"{(int)span.TotalSeconds} sn";
        }
    }
}
