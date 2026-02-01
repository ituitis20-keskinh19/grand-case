public static class PlayerDataComparer
{
    public static int Compare(PlayerData a, PlayerData b)
    {
        int scoreCompare = b.score.CompareTo(a.score);
        if (scoreCompare != 0)
            return scoreCompare;

        return string.CompareOrdinal(a.id, b.id);
    }
}