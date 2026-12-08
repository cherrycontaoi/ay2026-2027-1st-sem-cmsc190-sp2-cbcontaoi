public static class PlayerStats
{
    public static string playerUniqueCode = "Player064-MC";
    public static float totalProfitEarned;

    public static void AddProfit(float amount)
    {
        totalProfitEarned += amount;
    }

    public static void ResetProfit()
    {
        totalProfitEarned = 0;
    }
}
