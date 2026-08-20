using System;
using IdleGame.Army;
using IdleGame.Core;
using IdleGame.Pets;
using UnityEngine;

namespace IdleGame.Battle
{
    public struct BattleFighterState
    {
        public ArmyCombatStats stats;
        public double currentHealth;
        public double maxHealth;

        public bool IsAlive => currentHealth > 0.0001d;
    }

    public struct BattleTickResult
    {
        public double playerDamageDealt;
        public double enemyDamageDealt;
        public double playerHealed;
        public double enemyHealed;
        public bool playerCrit;
        public bool enemyCrit;
        public bool playerCombo;
        public bool playerDodged;
    }

    public static class BattleCombatEngine
    {
        /// <summary>Hasar ve saldırı procları bu aralıkta birer vuruş (DPS saniyelik kalır).</summary>
        public const float TickIntervalSeconds = 0.2f;

        public const double ComboDamageMultiplier = 0.88d;

        public static BattleFighterState CreateFighter(ArmyCombatStats stats)
        {
            var maxHealth = Math.Max(1d, stats.health);
            return new BattleFighterState
            {
                stats = stats,
                maxHealth = maxHealth,
                currentHealth = maxHealth
            };
        }

        public static BattleTickResult ProcessTick(
            ref BattleFighterState player,
            ref BattleFighterState enemy,
            PetCombatModifiers petMods = default)
        {
            var result = new BattleTickResult();

            if (player.IsAlive && enemy.IsAlive)
            {
                var playerHit = RollDamage(player.stats, out var playerCrit);
                result.playerCrit = playerCrit;
                result.playerDamageDealt = ApplyDamage(ref enemy, playerHit, player.stats);

                if (petMods.comboChance > 0f && enemy.IsAlive && UnityEngine.Random.value < petMods.comboChance)
                {
                    result.playerCombo = true;
                    var comboHit = playerHit * ComboDamageMultiplier;
                    result.playerDamageDealt += ApplyDamage(ref enemy, comboHit, player.stats);
                }

                if (enemy.IsAlive)
                {
                    var enemyHit = RollDamage(enemy.stats, out var enemyCrit);
                    result.enemyCrit = enemyCrit;

                    if (petMods.dodgeChance > 0f && UnityEngine.Random.value < petMods.dodgeChance)
                    {
                        result.playerDodged = true;
                        result.enemyDamageDealt = 0d;
                    }
                    else
                    {
                        result.enemyDamageDealt = ApplyDamage(ref player, enemyHit, enemy.stats);
                    }
                }
            }

            if (player.IsAlive)
                result.playerHealed = TryHeal(ref player);

            if (enemy.IsAlive)
                result.enemyHealed = TryHeal(ref enemy);

            return result;
        }

        /// <summary>Ölümsüz boss: sadece oyuncu vurur, düşman hasar vermez.</summary>
        public static BattleTickResult ProcessImmortalDamageTick(
            ref BattleFighterState player,
            ref BattleFighterState enemy,
            PetCombatModifiers petMods = default)
        {
            var result = new BattleTickResult();

            if (player.IsAlive && enemy.IsAlive)
            {
                var playerHit = RollDamage(player.stats, out var playerCrit);
                result.playerCrit = playerCrit;
                result.playerDamageDealt = ApplyDamage(ref enemy, playerHit, player.stats);

                if (petMods.comboChance > 0f && enemy.IsAlive && UnityEngine.Random.value < petMods.comboChance)
                {
                    result.playerCombo = true;
                    var comboHit = playerHit * ComboDamageMultiplier;
                    result.playerDamageDealt += ApplyDamage(ref enemy, comboHit, player.stats);
                }
            }

            return result;
        }

        public static string FormatTickStatusLine(BattleTickResult tick)
        {
            var playerCrit = tick.playerCrit ? " KRİT!" : "";
            var enemyCrit = tick.enemyCrit ? " KRİT!" : "";
            var petNote = tick.playerCombo ? " · KOMBO" : "";
            if (tick.playerDodged)
                petNote += " · KAÇINMA";

            return "Vurduğun: " + NumberFormatUtility.Format(tick.playerDamageDealt) + playerCrit + petNote +
                   " · Aldığın: " + NumberFormatUtility.Format(tick.enemyDamageDealt) + enemyCrit +
                   (tick.playerHealed > 0d ? " · Ordu +" + NumberFormatUtility.Format(tick.playerHealed) : "") +
                   (tick.enemyHealed > 0d ? " · Düşman +" + NumberFormatUtility.Format(tick.enemyHealed) : "");
        }

        static double RollDamage(ArmyCombatStats stats, out bool crit)
        {
            var dps = Math.Max(0d, stats.dps);
            crit = stats.critChance > 0f && UnityEngine.Random.value < stats.critChance;
            var multiplier = crit ? 1d + Math.Max(0f, stats.critDamageBonus) : 1d;
            return dps * TickIntervalSeconds * multiplier;
        }

        static double ApplyDamage(ref BattleFighterState target, double rawDamage, ArmyCombatStats attackerStats)
        {
            if (!target.IsAlive || rawDamage <= 0d)
                return 0d;

            var attackerDps = Math.Max(1d, attackerStats.dps);
            var mitigated = MitigateDamage(rawDamage, target.stats.armor, attackerDps);
            target.currentHealth = Math.Max(0d, target.currentHealth - mitigated);
            return mitigated;
        }

        /// <summary>
        /// Zırh azaltması = f(zırh / saldıran DPS). Düşük DPS'e karşı zırh daha az işler; tavan ~%42.
        /// </summary>
        const double ArmorRatioScale = 7.5d;
        const double MaxMitigation = 0.36d;

        public static double MitigateDamage(double rawDamage, double armor, double attackerDps)
        {
            if (rawDamage <= 0d)
                return 0d;

            armor = Math.Max(0d, armor);
            attackerDps = Math.Max(1d, attackerDps);

            var armorToDps = armor / attackerDps;
            var mitigation = armorToDps / (armorToDps + ArmorRatioScale);
            if (mitigation > MaxMitigation)
                mitigation = MaxMitigation;

            return rawDamage * (1d - mitigation);
        }

        static double TryHeal(ref BattleFighterState fighter)
        {
            if (!fighter.IsAlive)
                return 0d;

            var chance = Mathf.Clamp01(fighter.stats.healChance) * TickIntervalSeconds;
            if (chance <= 0f || UnityEngine.Random.value >= chance)
                return 0d;

            var amount = Math.Max(0d, fighter.stats.healAmount);
            if (amount <= 0d)
                return 0d;

            var before = fighter.currentHealth;
            fighter.currentHealth = Math.Min(fighter.maxHealth, fighter.currentHealth + amount);
            return fighter.currentHealth - before;
        }
    }
}
