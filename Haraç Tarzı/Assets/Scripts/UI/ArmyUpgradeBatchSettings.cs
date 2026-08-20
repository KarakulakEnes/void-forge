using System;

namespace IdleGame.UI
{
    public static class ArmyUpgradeBatchSettings
    {
        public static readonly int[] Multipliers = { 1, 3, 5, 10, 20 };

        static int selectedIndex;

        public static event Action OnChanged;

        public static int Multiplier => Multipliers[selectedIndex];

        public static int SelectedIndex => selectedIndex;

        public static void SetSelectedIndex(int index)
        {
            if (index < 0 || index >= Multipliers.Length)
                return;

            if (selectedIndex == index)
                return;

            selectedIndex = index;
            OnChanged?.Invoke();
        }
    }
}
