using System;
using IdleGame.Units;
using UnityEngine;

namespace IdleGame.Core
{
    /// <summary>
    /// Tüm satır seviyelerini izler; her eşikte her satır geçtiyse global hız bonusu uygular.
    /// </summary>
    public class IdleRowSpeedManager : MonoBehaviour
    {
        public static IdleRowSpeedManager Instance { get; private set; }

        public const int RowCount = 10;

        readonly int[] rowLevels = new int[RowCount];
        int cachedGlobalHalvings = -1;

        public event Action OnSpeedBonusesChanged;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        void Start()
        {
            RefreshFromScene();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void ReportRowLevel(int rowNumber, int level)
        {
            var index = rowNumber - 1;
            if (index < 0 || index >= RowCount)
                return;

            level = Mathf.Max(0, level);
            if (rowLevels[index] == level)
                return;

            rowLevels[index] = level;
            cachedGlobalHalvings = -1;
            OnSpeedBonusesChanged?.Invoke();
        }

        public int GetGlobalHalvingCount()
        {
            if (cachedGlobalHalvings < 0)
                cachedGlobalHalvings = IdleUnitEconomy.CountGlobalSpeedHalvings(rowLevels);

            return cachedGlobalHalvings;
        }

        public void RefreshFromScene()
        {
            Array.Clear(rowLevels, 0, RowCount);

            var units = FindObjectsByType<IncomeUnit>(FindObjectsInactive.Include);
            foreach (var unit in units)
            {
                var index = unit.RowNumber - 1;
                if (index >= 0 && index < RowCount)
                    rowLevels[index] = Mathf.Max(0, unit.Level);
            }

            cachedGlobalHalvings = -1;
            OnSpeedBonusesChanged?.Invoke();
        }
    }
}
