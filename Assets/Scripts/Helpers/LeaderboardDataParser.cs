using UnityEngine;
using System.Collections.Generic;

public static class LeaderboardDataParser
{
    public static List<PlayerData> ParseLeaderboardData(string jsonString)
    {
        if (string.IsNullOrEmpty(jsonString))
        {
            Debug.LogError("JSON string is null or empty.");
            return new List<PlayerData>();
        }

        try
        {
            LeaderboardData leaderboardData = JsonUtility.FromJson<LeaderboardData>(jsonString);

            if (leaderboardData != null && leaderboardData.players != null)
            {
                List<PlayerData> sortedList = leaderboardData.players;
                sortedList.Sort(PlayerDataComparer.Compare);

                for (int i = 0; i < sortedList.Count; i++)
                {
                    sortedList[i].rank = i + 1;
                }

                return sortedList;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to parse JSON: {e.Message}");
        }

        return new List<PlayerData>();
    }
}