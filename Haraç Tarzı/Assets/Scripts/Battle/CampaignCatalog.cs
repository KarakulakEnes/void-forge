using System;
using IdleGame.Army;
using UnityEngine;

namespace IdleGame.Battle
{
    public struct CampaignBossDefinition
    {
        public int stage;
        public string bossName;
        public int unlocksRowNumber;
    }

    public struct CampaignStageInfo
    {
        public int stage;
        public bool isBoss;
        public string displayName;
        public ArmyCombatStats enemyStats;
        public double goldReward;
        public int unlocksRowNumber;
    }

    public static class CampaignCatalog
    {
        public const int MaxStage = 5000;
        public const int LateCampaignDifficultyStart = 1000;

        /// <summary>Sv1000+ anında uygulanan taban çarpan (1.75–2.0 arası ayarlanabilir).</summary>
        public const double LateCampaignEntryMultiplier = 2.75d;

        static readonly CampaignBossDefinition[] Bosses =
        {
            new() { stage = 50, bossName = "Rotfang Alpha", unlocksRowNumber = 2 },
            new() { stage = 150, bossName = "The Hollow Butcher", unlocksRowNumber = 3 },
            new() { stage = 300, bossName = "Plague Beast", unlocksRowNumber = 4 },
            new() { stage = 500, bossName = "Ashen Widow", unlocksRowNumber = 5 },
            new() { stage = 750, bossName = "The Bone Collector", unlocksRowNumber = 6 },
            new() { stage = 1000, bossName = "Void Knight Serakel", unlocksRowNumber = 7 },
            new() { stage = 1500, bossName = "The Drowned King", unlocksRowNumber = 8 },
            new() { stage = 2200, bossName = "Warden of the Black Gate", unlocksRowNumber = 9 },
            new() { stage = 3000, bossName = "The Crimson Tyrant", unlocksRowNumber = 10 },
            new() { stage = 5000, bossName = "The Eternal Lich", unlocksRowNumber = -1 }
        };

        public static int GetCampaignUnlockStageForRow(int rowNumber)
        {
            if (rowNumber <= 1)
                return 0;

            for (var i = 0; i < Bosses.Length; i++)
            {
                if (Bosses[i].unlocksRowNumber == rowNumber)
                    return Bosses[i].stage;
            }

            return MaxStage;
        }

        public static bool TryGetBoss(int stage, out CampaignBossDefinition boss)
        {
            for (var i = 0; i < Bosses.Length; i++)
            {
                if (Bosses[i].stage != stage)
                    continue;

                boss = Bosses[i];
                return true;
            }

            boss = default;
            return false;
        }

        public static CampaignStageInfo GetStage(int stage)
        {
            stage = Math.Max(1, Math.Min(MaxStage, stage));
            var isBoss = TryGetBoss(stage, out var boss);
            var powerScalar = GetEnemyPower(stage, isBoss);

            return new CampaignStageInfo
            {
                stage = stage,
                isBoss = isBoss,
                displayName = isBoss ? boss.bossName : "Yol Tehdidi " + stage,
                enemyStats = BuildEnemyStats(stage, powerScalar, isBoss),
                goldReward = GetGoldReward(stage, isBoss),
                unlocksRowNumber = isBoss ? boss.unlocksRowNumber : -1
            };
        }

        // Sv1 ordu (4 sınıf lv1, ekipmansız) — düşman ölçeği buna göre
        const double FreshArmyHealth = 120d;
        const double FreshArmyDps = 26d;
        const double FreshArmyArmor = 22d;

        /// <summary>1.0 ≈ taze oyuncu. Sv1 ~0.62, sv10 ~0.98, sv30+ 1.15+</summary>
        public static double GetEnemyPower(int stage, bool isBoss)
        {
            var scalar = 0.52d
                         + Math.Log10(stage + 1d) * 0.4d
                         + stage * 0.006d;

            if (stage == 1)
                scalar *= 0.94d;

            if (isBoss)
                scalar *= 1.14d + Math.Min(0.2d, stage * 0.0004d);

            if (stage >= LateCampaignDifficultyStart)
                scalar *= GetLateCampaignDifficultyMultiplier(stage, isBoss);

            return Math.Max(0.35d, scalar);
        }

        /// <summary>Sv999: 1.0 · Sv1000+: ~1.85x taban, sonra sv5000'e kadar kademeli artış.</summary>
        public static double GetLateCampaignDifficultyMultiplier(int stage, bool isBoss)
        {
            if (stage < LateCampaignDifficultyStart)
                return 1d;

            var over = stage - LateCampaignDifficultyStart;
            var span = Math.Max(1, MaxStage - LateCampaignDifficultyStart);
            var t = over / (double)span;

            var mult = LateCampaignEntryMultiplier
                       + over * 0.0011d
                       + Math.Pow(t, 1.4d) * 2.4d;

            if (isBoss)
                mult *= 1.12d + t * 0.28d;

            return mult;
        }

        static ArmyCombatStats BuildEnemyStats(int stage, double powerScalar, bool isBoss)
        {
            // Can daha kısa; DPS/zırh daha agresif (zırh/DPS oranı savaş hissini taşır)
            var hpFactor = 0.86d + stage * 0.036d;
            var dpsFactor = 1.08d + stage * 0.062d;
            var armorFactor = 0.62d + stage * 0.021d;

            var stats = new ArmyCombatStats
            {
                health = FreshArmyHealth * powerScalar * hpFactor * (isBoss ? 1.1d : 1d),
                armor = FreshArmyArmor * powerScalar * armorFactor,
                dps = FreshArmyDps * powerScalar * dpsFactor * (isBoss ? 1.1d : 1d)
            };

            ApplyEnemyCombatTraits(ref stats, stage, isBoss);
            return ArmyCombatBalance.NormalizeForCombat(stats);
        }

        /// <summary>Kritik ve iyileştirme — aşama arttıkça; boss'larda daha yüksek.</summary>
        static void ApplyEnemyCombatTraits(ref ArmyCombatStats stats, int stage, bool isBoss)
        {
            var progress = stage < LateCampaignDifficultyStart
                ? stage / (float)MaxStage
                : 0.2f + (stage - LateCampaignDifficultyStart) / (float)(MaxStage - LateCampaignDifficultyStart) * 0.8f;

            var critRamp = Mathf.Clamp01((stage - 6) / 48f);

            stats.critChance = 0.02f + critRamp * (0.055f + stage * 0.00115f);
            if (isBoss)
                stats.critChance += 0.022f + Mathf.Min(0.06f, stage * 0.00014f);

            if (stage >= LateCampaignDifficultyStart)
            {
                var lateT = (stage - LateCampaignDifficultyStart) / (float)(MaxStage - LateCampaignDifficultyStart);
                stats.critChance += 0.012f + lateT * 0.045f;
                if (isBoss)
                    stats.critChance += 0.01f + lateT * 0.022f;
            }

            stats.critChance = Mathf.Clamp(stats.critChance, 0f, isBoss ? 0.32f : 0.28f);
            stats.critDamageBonus = 0.42f + stats.critChance * (isBoss ? 2.6f : 2.1f);

            var healRamp = Mathf.Clamp01((stage - 10) / 50f);
            stats.healChance = healRamp * (0.022f + progress * 0.05f);
            if (isBoss)
                stats.healChance += 0.015f + Mathf.Min(0.045f, stage * 0.00007f);

            if (stage >= LateCampaignDifficultyStart)
            {
                var lateT = (stage - LateCampaignDifficultyStart) / (float)(MaxStage - LateCampaignDifficultyStart);
                stats.healChance += 0.015f + lateT * 0.05f;
            }

            stats.healChance = Mathf.Clamp(stats.healChance, 0f, isBoss ? 0.18f : 0.15f);

            if (stats.healChance <= 0.0001f)
            {
                stats.healAmount = 0d;
                return;
            }

            var healPercent = (0.006d + progress * 0.014d) * (isBoss ? 1.45d : 1d);
            stats.healAmount = Math.Max(1d, stats.health * healPercent);
        }

        static double GetGoldReward(int stage, bool isBoss)
        {
            // Gelir satırlarıyla uyum: ~2–5 Black Market turu / aşama (sv~180 civarı)
            // Saf üstel 1.115 çok hızlı büyüyordu (sv188 ≈ 4.6B).
            var reward = 22d * Math.Pow(stage, 1.22d) * Math.Pow(1.026d, stage);
            if (isBoss)
                reward *= 2.35d;
            return reward;
        }
    }
}
