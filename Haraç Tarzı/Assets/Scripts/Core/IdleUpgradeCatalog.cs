using System;

namespace IdleGame.Core
{
    public static class IdleUpgradeCatalog
    {
        public const int Count = 95;

        static IdleUpgradeEntry[] entries;

        public static IdleUpgradeEntry[] Entries
        {
            get
            {
                if (entries == null)
                    entries = Build();
                return entries;
            }
        }

        public static IdleUpgradeEntry Get(int id)
        {
            var list = Entries;
            if (id < 0 || id >= list.Length)
                return default;
            return list[id];
        }

        static IdleUpgradeEntry[] Build()
        {
            var list = new IdleUpgradeEntry[Count];
            var i = 0;
            list[i++] = Row(1, 250_000, 3);
            list[i++] = Row(2, 500_000, 3);
            list[i++] = Row(3, 1_000_000, 3);
            list[i++] = Row(4, 5_000_000, 3);
            list[i++] = Row(5, 10_000_000, 3);
            list[i++] = Row(6, 25_000_000, 3);
            list[i++] = Row(7, 500_000_000, 3);
            list[i++] = Row(8, 10_000_000_000, 3);
            list[i++] = Row(9, 50_000_000_000, 3);
            list[i++] = Row(10, 250_000_000_000, 3);
            list[i++] = All(1_000_000_000_000, 3);

            list[i++] = Row(1, 20_000_000_000_000, 5);
            list[i++] = Row(2, 50_000_000_000_000, 5);
            list[i++] = Row(3, 100_000_000_000_000, 5);
            list[i++] = Row(4, 500_000_000_000_000, 5);
            list[i++] = Row(5, 1e15, 5);
            list[i++] = Row(6, 2e15, 5);
            list[i++] = Row(7, 5e15, 5);
            list[i++] = Row(8, 7e15, 5);
            list[i++] = Row(9, 10e15, 5);
            list[i++] = Row(10, 20e15, 5);
            list[i++] = All(50e15, 5);
            list[i++] = LevelBonus(100e15, 0.01f);

            list[i++] = Row(1, 250e15, 9);
            list[i++] = Row(2, 500e15, 9);
            list[i++] = Row(3, 750e15, 9);
            list[i++] = Row(4, 1e18, 9);
            list[i++] = Row(5, 2e18, 9);
            list[i++] = Row(6, 3e18, 9);
            list[i++] = Row(7, 5e18, 9);
            list[i++] = Row(8, 7e18, 9);
            list[i++] = Row(9, 10e18, 9);
            list[i++] = Row(10, 20e18, 9);
            list[i++] = All(50e18, 9);
            list[i++] = LevelBonus(100e18, 0.01f);

            list[i++] = Row(1, 250e18, 11);
            list[i++] = Row(2, 500e18, 11);
            list[i++] = Row(3, 750e18, 11);
            list[i++] = Row(4, 1e21, 11);
            list[i++] = Row(5, 2e21, 11);
            list[i++] = Row(6, 3e21, 11);
            list[i++] = Row(7, 5e21, 11);
            list[i++] = Row(8, 7e21, 11);
            list[i++] = Row(9, 10e21, 11);
            list[i++] = Row(10, 20e21, 11);
            list[i++] = All(50e21, 11);
            list[i++] = LevelBonus(100e21, 0.02f);

            // Geç oyun — x25 (~1 Sp – 80 Sp)
            list[i++] = Row(1, 1e24, 25);
            list[i++] = Row(2, 1.8e24, 25);
            list[i++] = Row(3, 3e24, 25);
            list[i++] = Row(4, 5e24, 25);
            list[i++] = Row(5, 7.5e24, 25);
            list[i++] = Row(6, 11e24, 25);
            list[i++] = Row(7, 16e24, 25);
            list[i++] = Row(8, 22e24, 25);
            list[i++] = Row(9, 30e24, 25);
            list[i++] = Row(10, 40e24, 25);
            list[i++] = All(55e24, 25);
            list[i++] = LevelBonus(80e24, 0.025f);

            // x50 (~400 Sp – ~35 Ok) — Wanderer x50 = 400 Sp
            list[i++] = Row(1, 4e26, 50);
            list[i++] = Row(2, 8e26, 50);
            list[i++] = Row(3, 1.4e27, 50);
            list[i++] = Row(4, 2.2e27, 50);
            list[i++] = Row(5, 3.2e27, 50);
            list[i++] = Row(6, 4.5e27, 50);
            list[i++] = Row(7, 6.5e27, 50);
            list[i++] = Row(8, 9e27, 50);
            list[i++] = Row(9, 13e27, 50);
            list[i++] = Row(10, 19e27, 50);
            list[i++] = All(26e27, 50);
            list[i++] = LevelBonus(35e27, 0.04f);

            // x100 (~40 Ok – ~60 No) — Ok üstü birim (No)
            list[i++] = Row(1, 45e27, 100);
            list[i++] = Row(2, 7e28, 100);
            list[i++] = Row(3, 1.2e29, 100);
            list[i++] = Row(4, 2e29, 100);
            list[i++] = Row(5, 3.5e29, 100);
            list[i++] = Row(6, 6e29, 100);
            list[i++] = Row(7, 1e30, 100);
            list[i++] = Row(8, 2e30, 100);
            list[i++] = Row(9, 5e30, 100);
            list[i++] = Row(10, 10e30, 100);
            list[i++] = All(25e30, 100);
            list[i++] = LevelBonus(60e30, 0.06f);

            // x1000 — maliyetler 1e38'ten kümülatif (100e36 yerine açık üs)
            list[i++] = Row(1, 1e33, 1000);
            list[i++] = Row(2, 2e33, 1000);
            list[i++] = Row(3, 4e33, 1000);
            list[i++] = Row(4, 8e33, 1000);
            list[i++] = Row(5, 1.6e34, 1000);
            list[i++] = Row(6, 3.2e34, 1000);
            list[i++] = Row(7, 6.4e34, 1000);
            list[i++] = Row(8, 1.28e35, 1000);
            list[i++] = Row(9, 2.56e35, 1000);
            list[i++] = Row(10, 5.12e35, 1000);
            list[i++] = All(1.024e36, 1000);
            list[i++] = LevelBonus(2.048e36, 0.2f);

            for (var j = 0; j < list.Length; j++)
                list[j].id = j;

            ValidateMonotonicCosts(list);
            return list;
        }

        static IdleUpgradeEntry Row(int row, double cost, double mult) => new()
        {
            cost = cost,
            effectType = IdleUpgradeEffectType.RowIncomeMultiplier,
            rowNumber = row,
            incomeMultiplier = mult
        };

        static IdleUpgradeEntry All(double cost, double mult) => new()
        {
            cost = cost,
            effectType = IdleUpgradeEffectType.AllRowsIncomeMultiplier,
            incomeMultiplier = mult
        };

        static IdleUpgradeEntry LevelBonus(double cost, float add) => new()
        {
            cost = cost,
            effectType = IdleUpgradeEffectType.LevelBonusPerLevel,
            levelBonusAdd = add
        };

        /// <summary>Liste sırasında fiyat asla düşmemeli (UI #59 → #60 gibi).</summary>
        static void ValidateMonotonicCosts(IdleUpgradeEntry[] list)
        {
            for (var j = 1; j < list.Length; j++)
            {
                if (list[j].cost >= list[j - 1].cost)
                    continue;

                throw new InvalidOperationException(
                    $"IdleUpgradeCatalog: #{j + 1} ({list[j].cost}) < #{j} ({list[j - 1].cost}). " +
                    "Katalog sırasında maliyetler kümülatif artmalı.");
            }
        }
    }
}
