using System;
using System.Collections;
using IdleGame.Army;
using IdleGame.Core;
using IdleGame.Pets;
using UnityEngine;

namespace IdleGame.Battle
{
    public class SpecialBossBattleManager : MonoBehaviour
    {
        public static SpecialBossBattleManager Instance { get; private set; }

        public event Action<BattleTickResult, BattleFighterState, BattleFighterState> OnBattleTick;
        public event Action<SpecialBossFightResult> OnFightEnded;

        public bool IsRunning { get; private set; }
        public SpecialBossType ActiveBoss { get; private set; }
        public float ImmortalTimeRemaining { get; private set; }
        public double ImmortalDamageDealt { get; private set; }

        Coroutine fightRoutine;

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

        public void StopFight()
        {
            if (fightRoutine != null)
            {
                StopCoroutine(fightRoutine);
                fightRoutine = null;
            }

            IsRunning = false;
        }

        public bool TryStartFight(SpecialBossType type)
        {
            if (IsRunning || SpecialBossManager.Instance == null || ArmyRosterManager.Instance == null)
                return false;

            if (!SpecialBossManager.Instance.CanStartFight(type))
                return false;

            if (!SpecialBossManager.Instance.TryConsumeAttempt(type))
                return false;

            fightRoutine = type == SpecialBossType.Immortal
                ? StartCoroutine(RunImmortalFight())
                : StartCoroutine(RunLevelBossFight(type));

            return true;
        }

        IEnumerator RunImmortalFight()
        {
            IsRunning = true;
            ActiveBoss = SpecialBossType.Immortal;
            ImmortalDamageDealt = 0d;
            ImmortalTimeRemaining = SpecialBossEconomy.ImmortalDurationSeconds;

            var cleared = CampaignManager.Instance != null ? CampaignManager.Instance.HighestClearedStage : 1;
            var playerStats = ArmyRosterManager.Instance.GetTotalArmyStats();
            var enemyStats = SpecialBossCatalog.GetImmortalBossStats(cleared);

            var player = BattleCombatEngine.CreateFighter(playerStats);
            var enemy = BattleCombatEngine.CreateFighter(enemyStats);
            var petMods = PetManager.Instance != null
                ? PetManager.Instance.GetEquippedPetModifiers()
                : PetCombatModifiers.None;

            while (ImmortalTimeRemaining > 0f)
            {
                yield return new WaitForSeconds(BattleCombatEngine.TickIntervalSeconds);
                ImmortalTimeRemaining -= BattleCombatEngine.TickIntervalSeconds;
                if (ImmortalTimeRemaining < 0f)
                    ImmortalTimeRemaining = 0f;

                var tick = BattleCombatEngine.ProcessImmortalDamageTick(ref player, ref enemy, petMods);
                ImmortalDamageDealt += tick.playerDamageDealt;
                OnBattleTick?.Invoke(tick, player, enemy);
            }

            var clearedStage = CampaignManager.Instance != null ? CampaignManager.Instance.HighestClearedStage : 1;
            var gold = SpecialBossEconomy.GetImmortalGoldReward(ImmortalDamageDealt, clearedStage);

            if (gold > 0d && CurrencyManager.Instance != null)
                CurrencyManager.Instance.Add(gold);

            var result = new SpecialBossFightResult
            {
                bossType = SpecialBossType.Immortal,
                playerWon = true,
                damageDealt = ImmortalDamageDealt,
                goldReward = gold,
                immortalSecondsElapsed = SpecialBossEconomy.ImmortalDurationSeconds
            };

            FinishFight(result);
        }

        IEnumerator RunLevelBossFight(SpecialBossType type)
        {
            IsRunning = true;
            ActiveBoss = type;

            var level = SpecialBossManager.Instance.GetBossLevel(type);
            var playerStats = ArmyRosterManager.Instance.GetTotalArmyStats();
            var enemyStats = SpecialBossCatalog.GetLevelBossStats(type, level);

            var player = BattleCombatEngine.CreateFighter(playerStats);
            var enemy = BattleCombatEngine.CreateFighter(enemyStats);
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
            var result = new SpecialBossFightResult
            {
                bossType = type,
                playerWon = playerWon,
                bossLevel = level
            };

            if (playerWon)
            {
                if (type == SpecialBossType.ItemCard)
                {
                    result.itemCardsReward = SpecialBossEconomy.GetItemCardBossReward(level);
                    CardCurrencyManager.Instance?.AddItemCards(result.itemCardsReward);
                    SpecialBossManager.Instance.OnItemBossVictory();
                }
                else if (type == SpecialBossType.PetCard)
                {
                    result.petCardsReward = SpecialBossEconomy.GetPetCardBossReward(level);
                    CardCurrencyManager.Instance?.AddPetCards(result.petCardsReward);
                    SpecialBossManager.Instance.OnPetBossVictory();
                }
            }

            IdleGameSaveManager.Instance?.SaveToDisk();
            FinishFight(result);
        }

        void FinishFight(SpecialBossFightResult result)
        {
            IsRunning = false;
            fightRoutine = null;
            ImmortalTimeRemaining = 0f;
            OnFightEnded?.Invoke(result);
            IdleGameSaveManager.Instance?.SaveToDisk();
        }
    }
}
