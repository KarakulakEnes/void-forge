using System.Collections.Generic;
using IdleGame.Army;

namespace IdleGame.UI
{
    public struct ChestRarityDisplayEntry
    {
        public ItemRarity rarity;
        public float weightPercent;
        public bool isActiveDrop;
    }

    public static class ChestRarityDisplayUtility
    {
        public static int TotalRarityCount => ItemRarityCatalog.Count;

        public static void GetActiveEntries(int chestLevel, List<ChestRarityDisplayEntry> results)
        {
            results.Clear();
            var weights = ChestRarityTable.GetWeights(chestLevel);

            for (var i = 0; i < weights.Length; i++)
            {
                if (!ChestRarityTable.IsListedWeight(weights[i]))
                    continue;

                results.Add(new ChestRarityDisplayEntry
                {
                    rarity = (ItemRarity)i,
                    weightPercent = weights[i],
                    isActiveDrop = true
                });
            }
        }

        public static void GetAllEntries(int chestLevel, List<ChestRarityDisplayEntry> results)
        {
            results.Clear();
            var weights = ChestRarityTable.GetWeights(chestLevel);

            for (var i = 0; i < weights.Length; i++)
            {
                var weight = weights[i];
                results.Add(new ChestRarityDisplayEntry
                {
                    rarity = (ItemRarity)i,
                    weightPercent = weight,
                    isActiveDrop = ChestRarityTable.IsListedWeight(weight)
                });
            }
        }

        public static string FormatWeight(float weightPercent, bool isActiveDrop)
        {
            if (!isActiveDrop || weightPercent <= 0.0001f)
                return "—";

            return weightPercent >= 10f
                ? weightPercent.ToString("0.0") + "%"
                : weightPercent.ToString("0.##") + "%";
        }
    }
}
