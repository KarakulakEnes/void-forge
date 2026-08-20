using UnityEngine;

namespace IdleGame.Core
{
    [CreateAssetMenu(fileName = "IdleGameBalance", menuName = "Idle Game/Balance Table")]
    public class IdleGameBalanceTable : ScriptableObject
    {
        [SerializeField] IdleRowBalanceEntry[] rows;

        public int RowCount => rows?.Length ?? 0;

        public bool TryGetRow(int rowNumber, out IdleRowBalanceEntry entry)
        {
            entry = default;
            if (rows == null)
                return false;

            for (var i = 0; i < rows.Length; i++)
            {
                if (rows[i].rowNumber == rowNumber)
                {
                    entry = rows[i];
                    return true;
                }
            }

            return false;
        }

        public void ResetToDefaults()
        {
            rows = CreateDefaultRows();
        }

        /// <summary>Haraç oranları; row10 Sv1 ≈ 30 milyar.</summary>
        public static IdleRowBalanceEntry[] CreateDefaultRows()
        {
            const float ug = 1.149f;

            return new[]
            {
                Row(1, IdleRowDisplayNames.Get(1), 2.5f,
                    RewardCurveType.LinearByLevel, 1, 1f,
                    2.88, 2.88, ug, 1_000),

                Row(2, IdleRowDisplayNames.Get(2), 4.5f,
                    RewardCurveType.LinearByLevel, 90, 1f,
                    60, 69, ug, 15_000),

                Row(3, IdleRowDisplayNames.Get(3), 7f,
                    RewardCurveType.LinearByLevel, 810, 1f,
                    720, 828, 1.15f, 100_000),

                Row(4, IdleRowDisplayNames.Get(4), 10f,
                    RewardCurveType.LinearByLevel, 4_320, 1f,
                    8_640, 9_500, ug, 500_000),

                Row(5, IdleRowDisplayNames.Get(5), 14f,
                    RewardCurveType.LinearByLevel, 51_800, 1f,
                    103_600, 110_000, ug, 1_200_000),

                Row(6, IdleRowDisplayNames.Get(6), 19f,
                    RewardCurveType.LinearByLevel, 622_000, 1f,
                    1_240_000, 1_350_000, ug, 10_000_000),

                Row(7, IdleRowDisplayNames.Get(7), 26f,
                    RewardCurveType.LinearByLevel, 7_460_000, 1f,
                    14_930_000, 16_000_000, ug, 111_110_000),

                Row(8, IdleRowDisplayNames.Get(8), 36f,
                    RewardCurveType.LinearByLevel, 89_580_000, 1f,
                    179_160_000, 190_000_000, ug, 555_560_000),

                Row(9, IdleRowDisplayNames.Get(9), 50f,
                    RewardCurveType.LinearByLevel, 1_070_000_000, 1f,
                    2_150_000_000, 2_300_000_000, ug, 10_000_000_000),

                Row(10, IdleRowDisplayNames.Get(10), 72f,
                    RewardCurveType.LinearByLevel, 30_000_000_000, 1f,
                    25_790_000_000, 55_000_000_000, ug, 100_000_000_000),
            };
        }

        static IdleRowBalanceEntry Row(
            int number, string name, float cycle,
            RewardCurveType curve, double baseReward, float rewardGrowth,
            double unlock, double upgradeBase, float upgradeGrowth,
            double automationCost)
        {
            return new IdleRowBalanceEntry
            {
                rowNumber = number,
                displayName = name,
                baseCycleDuration = cycle,
                rewardCurve = curve,
                baseReward = baseReward,
                rewardGrowth = rewardGrowth,
                unlockCost = unlock,
                upgradeBase = upgradeBase,
                upgradeGrowth = upgradeGrowth,
                automationCost = automationCost
            };
        }

#if UNITY_EDITOR
        [ContextMenu("Reset To Default 10 Rows")]
        void ResetToDefaultsFromContextMenu()
        {
            ResetToDefaults();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
