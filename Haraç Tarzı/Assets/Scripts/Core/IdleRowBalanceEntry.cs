using System;
using UnityEngine;

namespace IdleGame.Core
{
    [Serializable]
    public struct IdleRowBalanceEntry
    {
        [Tooltip("1 = ilk satır")]
        public int rowNumber;
        public string displayName;

        [Header("Tur")]
        public float baseCycleDuration;

        [Header("Kazanç")]
        public RewardCurveType rewardCurve;
        [Tooltip("Sv1 kazancı (Linear) veya çarpan tabanı (diğer eğriler).")]
        public double baseReward;
        [Tooltip("Accelerating / Exponential eğrilerde kullanılır.")]
        public float rewardGrowth;

        [Header("Yükseltme")]
        public double unlockCost;
        [Tooltip("Sv1 → Sv2 ilk yükseltme maliyeti (Haraç'taki 2.88, 69, 828…).")]
        public double upgradeBase;
        [Tooltip("Level maliyeti çarpanı (~1.149 Haraç row1).")]
        public float upgradeGrowth;

        [Header("Otomasyon")]
        public double automationCost;
    }
}
