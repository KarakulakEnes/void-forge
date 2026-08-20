namespace IdleGame.Army
{
    public static class ArmyClassStatsDatabase
    {
        public static ArmyCombatStats GetBaseStats(ArmyClassType type, int level) =>
            ArmyClassLevelEconomy.GetStatsForLevel(type, level);
    }
}
