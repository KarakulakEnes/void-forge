namespace IdleGame.Core
{
    public static class IdleRowDisplayNames
    {
        static readonly string[] Names =
        {
            "Wanderer Camp",
            "Scavenger Caravan",
            "Black Market",
            "Forsaken Inn",
            "Smuggler Network",
            "Relic Workshop",
            "Shadow Guild",
            "Hollow Port",
            "Crimson Citadel",
            "Eternal Throne"
        };

        public static string Get(int rowNumber)
        {
            var index = rowNumber - 1;
            if (index < 0 || index >= Names.Length)
                return "Satır " + rowNumber;
            return Names[index];
        }
    }
}
