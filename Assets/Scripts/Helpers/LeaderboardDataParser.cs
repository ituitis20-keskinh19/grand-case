using UnityEngine;
using System.Collections.Generic;
using System.Linq;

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
                var sortedList = leaderboardData.players.OrderByDescending(p => p.score).ToList();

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