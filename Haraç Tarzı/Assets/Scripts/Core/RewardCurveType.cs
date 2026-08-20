namespace IdleGame.Core
{
    public enum RewardCurveType
    {
        /// <summary>Haraç row1: kazanç = taban × seviye (1, 2, 3…)</summary>
        LinearByLevel = 0,
        /// <summary>taban × seviye × büyüme^(seviye-1) — hızlı yükselen kazanç</summary>
        Accelerating = 1,
        /// <summary>taban × büyüme^(seviye-1)</summary>
        Exponential = 2
    }
}
