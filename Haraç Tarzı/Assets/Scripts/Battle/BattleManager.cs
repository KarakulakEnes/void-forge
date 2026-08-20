using System;
using System.Collections;
using IdleGame.Army;
using IdleGame.Core;
using IdleGame.Pets;
using UnityEngine;

namespace IdleGame.Battle
{
    public class BattleManager : MonoBehaviour
    {
        public static BattleManager Instance { get; private set; }

        public event Action<BattleTickResult, BattleFighterState, BattleFighterState> OnBattleTick;
        public event Action<bool, int, double, int, int> OnBattleEnded;

        public bool IsBattleRunning { get; private set; }
        public int ActiveStage { get; private set; }

        Coroutine battleRoutine;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool TryStartBattle(int stage)
        {
            if (IsBattleRunning)
                return false;

            if (CampaignManager.Instance == null || !CampaignManager.Instance.IsStageUnlocked(stage))
                return false;

            if (ArmyRosterManager.Instance == null)
                return false;

            if (BattleResourcesManager.Instance != null && !BattleResourcesManager.Instance.TryBeginBattle(stage))
                return false;

            battleRoutine = StartCoroutine(RunBattle(stage));
            return true;
        }

        public void StopBattle()
        {
            if (battleRoutine != null)
            {
                StopCoroutine(battleRoutine);
                battleRoutine = null;
            }

            IsBattleRunning = false;
        }

        IEnumerator RunBattle(int stage)
        {
            IsBattleRunning = true;
            ActiveStage = stage;

            var playerStats = ArmyRosterManager.Instance.GetTotalArmyStats();
            var enemyInfo = CampaignCatalog.GetStage(stage);

            var player = BattleCombatEngine.CreateFighter(playerStats);
            var enemy = BattleCombatEngine.CreateFighter(enemyInfo.enemyStats);
            var petMods = PetManager.Instance != null
                ? PetManager.Instance.GetEquippedPetModifiers()
                : PetCombatModifiers.None;

            while (player.IsAlive && enemy.IsAlive)
            {
                yield return new WaitForSeconds(BattleCombatEngine.TickIntervalSeconds);

                var tick = BattleCombatEngine.ProcessTick(ref player, ref enemy, petMods);
                OnBattleTick?.Invoke(tick, player, enemy);
            }

            var playerWon = player.IsAlive && !enemy.IsAlive;
            double gold = 0d;
            var itemCards = 0;
            var unlockedRow = -1;

            if (playerWon)
                CampaignManager.Instance?.TryRecordVictory(stage, out gold, out itemCards, out unlockedRow);
            else
                BattleResourcesManager.Instance?.OnDefeat();

            IsBattleRunning = false;
            battleRoutine = null;
            OnBattleEnded?.Invoke(playerWon, stage, gold, unlockedRow, itemCards);
        }
    }
}
