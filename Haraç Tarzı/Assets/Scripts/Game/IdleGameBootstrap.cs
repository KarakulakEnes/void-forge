using IdleGame.Army;
using IdleGame.Battle;
using IdleGame.Core;
using IdleGame.Pets;
using IdleGame.UI;
using UnityEngine;

namespace IdleGame.Game
{
    /// <summary>
    /// Kayıt yöneticisini ve (yoksa) CurrencyManager'ı sahne başında hazırlar.
    /// </summary>
    [DefaultExecutionOrder(-150)]
    public class IdleGameBootstrap : MonoBehaviour
    {
        void Awake()
        {
            if (IdleGameSaveManager.Instance == null)
            {
                var saveGo = new GameObject("IdleGameSaveManager");
                saveGo.AddComponent<IdleGameSaveManager>();
            }

            if (IdleRowSpeedManager.Instance == null)
            {
                var speedGo = new GameObject("IdleRowSpeedManager");
                speedGo.AddComponent<IdleRowSpeedManager>();
            }

            EnsurePlayerLevelManager();
            EnsureUpgradeManager();
            EnsureArmyRosterManager();
            EnsureArmyEquipmentManager();
            EnsureCampaignManager();
            EnsureBattleResourcesManager();
            EnsurePetManager();
            EnsureRewardedAdManager();
            EnsureRewardedAdUi();
            EnsureBattleManager();
            EnsureSpecialBossManagers();
            EnsureCardCurrencyManager();

            if (CurrencyManager.Instance != null)
                return;

            var go = new GameObject("CurrencyManager");
            go.AddComponent<CurrencyManager>();
        }

        static void EnsureSpecialBossManagers()
        {
            if (SpecialBossManager.Instance == null)
            {
                var go = new GameObject("SpecialBossManager");
                go.AddComponent<SpecialBossManager>();
            }

            if (SpecialBossBattleManager.Instance == null)
            {
                var go = new GameObject("SpecialBossBattleManager");
                go.AddComponent<SpecialBossBattleManager>();
            }
        }

        static void EnsureCardCurrencyManager()
        {
            if (CardCurrencyManager.Instance != null)
                return;

            var go = new GameObject("CardCurrencyManager");
            go.AddComponent<CardCurrencyManager>();
        }

        static void EnsurePlayerLevelManager()
        {
            if (PlayerLevelManager.Instance != null)
                return;

            var go = new GameObject("PlayerLevelManager");
            go.AddComponent<PlayerLevelManager>();
        }

        static void EnsureUpgradeManager()
        {
            if (IdleUpgradeManager.Instance != null)
                return;

            var go = new GameObject("IdleUpgradeManager");
            go.AddComponent<IdleUpgradeManager>();
        }

        static void EnsureArmyRosterManager()
        {
            if (ArmyRosterManager.Instance != null)
                return;

            var go = new GameObject("ArmyRosterManager");
            go.AddComponent<ArmyRosterManager>();
        }

        static void EnsureArmyEquipmentManager()
        {
            if (ArmyEquipmentManager.Instance != null)
                return;

            var go = new GameObject("ArmyEquipmentManager");
            go.AddComponent<ArmyEquipmentManager>();
        }

        static void EnsureCampaignManager()
        {
            if (CampaignManager.Instance != null)
                return;

            var go = new GameObject("CampaignManager");
            go.AddComponent<CampaignManager>();
        }

        static void EnsureBattleResourcesManager()
        {
            if (BattleResourcesManager.Instance != null)
                return;

            var go = new GameObject("BattleResourcesManager");
            go.AddComponent<BattleResourcesManager>();
        }

        static void EnsurePetManager()
        {
            if (PetManager.Instance != null)
                return;

            var go = new GameObject("PetManager");
            go.AddComponent<PetManager>();
        }

        static void EnsureRewardedAdManager()
        {
            if (RewardedAdManager.Instance != null)
                return;

            var go = new GameObject("RewardedAdManager");
            go.AddComponent<RewardedAdManager>();
        }

        static void EnsureRewardedAdUi()
        {
            var canvas = GameObject.Find("IdleGameCanvas");
            if (canvas == null)
                return;

            var root = canvas.transform.Find("Root");
            if (root == null)
                return;

            if (root.GetComponent<RewardedAdUiRuntimeSetup>() == null)
                root.gameObject.AddComponent<RewardedAdUiRuntimeSetup>();

            if (root.GetComponent<SpecialBossTabRuntimeSetup>() == null)
                root.gameObject.AddComponent<SpecialBossTabRuntimeSetup>();

            if (root.GetComponent<PlayerLevelUiRuntimeSetup>() == null)
                root.gameObject.AddComponent<PlayerLevelUiRuntimeSetup>();
        }

        static void EnsureBattleManager()
        {
            if (BattleManager.Instance != null)
                return;

            var go = new GameObject("BattleManager");
            go.AddComponent<BattleManager>();
        }
    }
}
