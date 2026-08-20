using System;
using System.Collections;
using UnityEngine;

namespace IdleGame.Core
{
    public class RewardedAdManager : MonoBehaviour
    {
        public static RewardedAdManager Instance { get; private set; }

        public const int DailyLimit = 3;
        public const int RewardDurationSeconds = 3600;
        public const float SimulatedAdWatchSeconds = 10f;

        public event Action OnStateChanged;

        public bool IsWatchingAd { get; private set; }
        public float WatchSecondsRemaining { get; private set; }
        public int UsesToday { get; private set; }

        public int RemainingUsesToday => Math.Max(0, DailyLimit - UsesToday);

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

        public bool CanStartWatch()
        {
            RefreshDailyReset();
            return !IsWatchingAd && RemainingUsesToday > 0 && GetPreviewReward() > 0d;
        }

        public double GetPreviewReward() =>
            IdleAutomatedIncomeCalculator.GetRewardForDurationSeconds(RewardDurationSeconds);

        public bool TryStartWatchAd()
        {
            if (!CanStartWatch())
                return false;

            StartCoroutine(WatchAdRoutine());
            return true;
        }

        IEnumerator WatchAdRoutine()
        {
            IsWatchingAd = true;
            var reward = GetPreviewReward();
            WatchSecondsRemaining = SimulatedAdWatchSeconds;
            NotifyChanged();

            while (WatchSecondsRemaining > 0f)
            {
                WatchSecondsRemaining -= Time.unscaledDeltaTime;
                if (WatchSecondsRemaining < 0f)
                    WatchSecondsRemaining = 0f;
                yield return null;
            }

            CurrencyManager.Instance?.Add(reward);
            UsesToday++;
            lastLocalDateTicks = DateTime.Now.Date.Ticks;
            IsWatchingAd = false;
            WatchSecondsRemaining = 0f;

            IdleGameSaveManager.Instance?.SaveToDisk();
            NotifyChanged();
        }

        public void ApplySave(int usesToday, long savedDateTicks)
        {
            UsesToday = Math.Max(0, usesToday);
            lastLocalDateTicks = savedDateTicks > 0 ? savedDateTicks : DateTime.Now.Date.Ticks;
            RefreshDailyReset();
            NotifyChanged();
        }

        public void CaptureSave(out int usesToday, out long dateTicks)
        {
            RefreshDailyReset();
            usesToday = UsesToday;
            dateTicks = lastLocalDateTicks;
        }

        public void ResetDailyUses()
        {
            UsesToday = 0;
            lastLocalDateTicks = DateTime.Now.Date.Ticks;
            NotifyChanged();
        }

        void RefreshDailyReset()
        {
            var today = DateTime.Now.Date.Ticks;
            if (lastLocalDateTicks != today)
            {
                UsesToday = 0;
                lastLocalDateTicks = today;
            }
        }

        void NotifyChanged() => OnStateChanged?.Invoke();
    }
}
