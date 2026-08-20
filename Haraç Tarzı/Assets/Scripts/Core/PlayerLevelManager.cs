using System;
using UnityEngine;

namespace IdleGame.Core
{
    public class PlayerLevelManager : MonoBehaviour
    {
        public static PlayerLevelManager Instance { get; private set; }

        [SerializeField] double lifetimeXp;
        [SerializeField] int playerLevel = 1;

        public event Action OnLevelChanged;

        public double LifetimeXp => lifetimeXp;
        public int PlayerLevel => playerLevel;

        public float EffectiveBonusPerLevel =>
            PlayerLevelEconomy.GetEffectiveBonusPerLevel(
                IdleUpgradeManager.Instance?.GetLevelBonusAdd() ?? 0f);

        public float EarningsMultiplier =>
            PlayerLevelEconomy.GetEarningsMultiplier(playerLevel, IdleUpgradeManager.Instance?.GetLevelBonusAdd() ?? 0f);

        public float BonusPercent =>
            PlayerLevelEconomy.GetBonusPercent(playerLevel, IdleUpgradeManager.Instance?.GetLevelBonusAdd() ?? 0f);

        public double XpInCurrentLevel =>
            PlayerLevelEconomy.GetXpProgressInCurrentLevel(lifetimeXp, playerLevel);

        public double XpNeededForNextLevel =>
            PlayerLevelEconomy.GetXpNeededForNextLevel(playerLevel);

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            playerLevel = Math.Max(1, playerLevel);
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void ApplySave(double xp, int level)
        {
            lifetimeXp = Math.Max(0, xp);
            var fromXp = PlayerLevelEconomy.GetLevelForTotalXp(lifetimeXp);
            playerLevel = Math.Max(Math.Max(1, level), fromXp);
            OnLevelChanged?.Invoke();
        }

        public void RegisterEarnings(double amount)
        {
            if (amount <= 0)
                return;

            lifetimeXp += amount;
            RecalculateLevelFromXp();
            OnLevelChanged?.Invoke();
        }

        void RecalculateLevelFromXp()
        {
            var computed = PlayerLevelEconomy.GetLevelForTotalXp(lifetimeXp);
            if (computed < 1)
                computed = 1;

            playerLevel = computed;
        }
    }
}
