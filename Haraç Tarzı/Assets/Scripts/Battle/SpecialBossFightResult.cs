namespace IdleGame.Battle
{
    public struct SpecialBossFightResult
    {
        public SpecialBossType bossType;
        public bool playerWon;
        public double damageDealt;
        public double goldReward;
        public int itemCardsReward;
        public int petCardsReward;
        public int bossLevel;
        public float immortalSecondsElapsed;
    }
}
