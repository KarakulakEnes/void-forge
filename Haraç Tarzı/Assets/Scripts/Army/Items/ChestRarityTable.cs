using UnityEngine;

namespace IdleGame.Army
{
    /// <summary>
    /// 5 tier kayan pencere; gaussian odak (sv ile kayar). Yeni tier'lar düşük, orta yüksek.
    /// Sv0: Kırık. Sv1–2: 2–3 tier. Sv3+: 5 tier listelenir. Tabloda görünen = düşebilen.
    /// </summary>
    public static class ChestRarityTable
    {
        const int ActiveWindowSize = 5;
        const float FocusPerLevel = 0.11f;
        const int SpreadSaturateLevel = 100;

        /// <summary>Normalize sonrası; altı bu eşiğin altındaysa düşmez / listede yok.</summary>
        public const float MinListedWeightPercent = 0.1f;

        /// <summary>5'li pencerede uç tier'lar için taban (yüzde, normalize sonrası).</summary>
        const float WindowEdgeFloorPercent = 0.15f;

        public static ItemRarity RollRarity(int chestLevel)
        {
            chestLevel = ClampLevel(chestLevel);
            var weights = GetWeights(chestLevel);
            var roll = Random.value * 100f;
            var cumulative = 0f;

            for (var i = 0; i < weights.Length; i++)
            {
                cumulative += weights[i];
                if (roll <= cumulative)
                    return (ItemRarity)i;
            }

            return ItemRarity.Kirlik;
        }

        public static float[] GetWeights(int chestLevel)
        {
            chestLevel = ClampLevel(chestLevel);
            var count = ItemRarityCatalog.Count;
            var weights = new float[count];

            if (chestLevel <= 0)
            {
                weights[0] = 100f;
                return weights;
            }

            var focus = chestLevel * FocusPerLevel;
            var tierCount = GetActiveTierCount(chestLevel);
            GetSlidingWindow(focus, tierCount, count, out var windowStart, out var windowEnd);

            var spread = Mathf.Lerp(0.92f, 0.78f, Mathf.Clamp01(chestLevel / (float)SpreadSaturateLevel));

            for (var i = windowStart; i <= windowEnd; i++)
            {
                var dist = i - focus;
                var w = Mathf.Exp(-(dist * dist) / (2f * spread * spread));

                if (dist >= 1.85f)
                    w *= 0.28f;

                if (dist < -0.35f)
                    w *= GetTierFade(i, focus);

                weights[i] = w;
            }

            Normalize(weights);

            if (tierCount >= ActiveWindowSize)
                LiftWindowTiersToListedMinimum(weights, windowStart, windowEnd);
            else
                CullBelowListedThreshold(weights);

            Normalize(weights);
            return weights;
        }

        public static bool IsListedWeight(float weightPercent) => weightPercent >= MinListedWeightPercent;

        static int GetActiveTierCount(int chestLevel)
        {
            if (chestLevel <= 0)
                return 1;
            if (chestLevel == 1)
                return 2;
            if (chestLevel == 2)
                return 3;
            return ActiveWindowSize;
        }

        static void GetSlidingWindow(float focus, int tierCount, int rarityCount, out int windowStart, out int windowEnd)
        {
            tierCount = Mathf.Clamp(tierCount, 1, ActiveWindowSize);
            var anchor = Mathf.RoundToInt(focus);

            windowStart = Mathf.Max(0, anchor - 2);
            windowEnd = Mathf.Min(rarityCount - 1, windowStart + tierCount - 1);

            if (windowEnd - windowStart + 1 < tierCount)
                windowStart = Mathf.Max(0, windowEnd - (tierCount - 1));
        }

        static float GetTierFade(int tierIndex, float focus)
        {
            if (tierIndex >= focus - 0.35f)
                return 1f;

            var depth = focus - tierIndex - 0.35f;
            return Mathf.Clamp01(1f - depth / 3.6f);
        }

        /// <summary>5 tier penceresindeki her satır listede kalsın (gaussian uçları sıfırlanmasın).</summary>
        static void LiftWindowTiersToListedMinimum(float[] weights, int windowStart, int windowEnd)
        {
            for (var i = windowStart; i <= windowEnd; i++)
            {
                if (weights[i] < WindowEdgeFloorPercent)
                    weights[i] = WindowEdgeFloorPercent;
            }
        }

        static void CullBelowListedThreshold(float[] weights)
        {
            for (var i = 0; i < weights.Length; i++)
            {
                if (weights[i] > 0f && weights[i] < MinListedWeightPercent)
                    weights[i] = 0f;
            }
        }

        static void Normalize(float[] weights)
        {
            var sum = 0f;
            for (var i = 0; i < weights.Length; i++)
                sum += weights[i];

            if (sum <= 0.0001f)
            {
                weights[0] = 100f;
                return;
            }

            for (var i = 0; i < weights.Length; i++)
                weights[i] = weights[i] / sum * 100f;
        }

        static int ClampLevel(int chestLevel) => chestLevel < 0 ? 0 : chestLevel;
    }
}
