using System;
using IdleGame.Army;
using IdleGame.Core;
using UnityEngine;

namespace IdleGame.Battle
{
    public class CampaignManager : MonoBehaviour
    {
        public static CampaignManager Instance { get; private set; }

        [SerializeField] int highestClearedStage;
        [SerializeField] int selectedStage = 1;

        public event Action OnCampaignChanged;

        public int HighestClearedStage => highestClearedStage;
        public int NextStage => Math.Min(CampaignCatalog.MaxStage, highestClearedStage + 1);
        public int SelectedStage
        {
            get => selectedStage;
            set => selectedStage = Math.Max(1, Math.Min(CampaignCatalog.MaxStage, value));
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            selectedStage = Math.Max(1, NextStage);
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool IsStageUnlocked(int stage) => stage <= NextStage;

        /// <summary>En az bir kez geçilmiş aşama — enerji harcanır.</summary>
        public bool IsClearedStage(int stage) => stage <= highestClearedStage;

        public bool IsRowUnlockedByCampaign(int rowNumber)
        {
            if (rowNumber <= 1)
                return true;

            var required = CampaignCatalog.GetCampaignUnlockStageForRow(rowNumber);
            return highestClearedStage >= required;
        }

        public int GetRequiredCampaignStageForRow(int rowNumber) =>
            CampaignCatalog.GetCampaignUnlockStageForRow(rowNumber);

        public CampaignStageInfo GetSelectedStageInfo() => CampaignCatalog.GetStage(selectedStage);

        public void SelectNextStage()
        {
            selectedStage = NextStage;
        }

        public bool TryRecordVictory(int stage, out double goldReward, out int itemCardsReward, out int unlockedRow)
        {
            goldReward = 0d;
            itemCardsReward = 0;
            unlockedRow = -1;

            if (stage > NextStage)
                return false;

            var info = CampaignCatalog.GetStage(stage);
            goldReward = info.goldReward;

            if (goldReward > 0d)
                CurrencyManager.Instance?.Add(goldReward);

            var isFirstClear = stage > highestClearedStage;
            if (isFirstClear)
            {
                itemCardsReward = CardCurrencyEconomy.RollCampaignItemCardDrop(stage, info.isBoss);
                CardCurrencyManager.Instance?.AddItemCards(itemCardsReward);

                highestClearedStage = stage;
                if (info.unlocksRowNumber > 0)
                    unlockedRow = info.unlocksRowNumber;
            }

            if (selectedStage <= highestClearedStage)
                selectedStage = NextStage;

            OnCampaignChanged?.Invoke();
            IdleGameSaveManager.Instance?.SaveToDisk();
            return true;
        }

        public void ApplySave(int clearedStage, int savedSelectedStage)
        {
            highestClearedStage = Math.Max(0, clearedStage);
            selectedStage = savedSelectedStage < 1 ? NextStage : Math.Min(savedSelectedStage, CampaignCatalog.MaxStage);
            if (selectedStage > NextStage)
                selectedStage = NextStage;

            OnCampaignChanged?.Invoke();
        }

        public void ResetCampaign()
        {
            highestClearedStage = 0;
            selectedStage = 1;
            OnCampaignChanged?.Invoke();
        }
    }
}
