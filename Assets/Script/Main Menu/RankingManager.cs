using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class RankingEntry
{
    public string Name;
    public int Score;
}

[Serializable]
public class RankingData
{
    public List<RankingEntry> Entries = new List<RankingEntry>();
}

public static class RankingManager
{
    public const int MaxEntries = 7;
    public const int MaxNameLength = 10;

    private const string Key = "ranking_v1";

    public static List<RankingEntry> Load()
    {
        string json = PlayerPrefs.GetString(Key, "");

        if (string.IsNullOrEmpty(json))
        {
            return new List<RankingEntry>();
        }

        RankingData data = JsonUtility.FromJson<RankingData>(json);
        return data != null ? data.Entries : new List<RankingEntry>();
    }

    // true se a pontuação entra no Top 7
    public static bool IsHighScore(int score)
    {
        if (score <= 0)
        {
            return false;
        }

        List<RankingEntry> entries = Load();
        return entries.Count < MaxEntries || score > entries[entries.Count - 1].Score;
    }

    // devolve a posição (0 = 1º lugar) ou -1 se não entrou
    public static int AddScore(string playerName, int score)
    {
        playerName = string.IsNullOrWhiteSpace(playerName) ? "JOGADOR" : playerName.Trim().ToUpper();

        if (playerName.Length > MaxNameLength)
        {
            playerName = playerName.Substring(0, MaxNameLength);
        }

        RankingEntry entry = new RankingEntry { Name = playerName, Score = score };

        List<RankingEntry> entries = Load();
        entries.Add(entry);
        entries = entries.OrderByDescending(e => e.Score).ToList();   // em empate, o mais antigo fica na frente

        int position = entries.IndexOf(entry);

        if (entries.Count > MaxEntries)
        {
            entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
        }

        Save(entries);
        return position < MaxEntries ? position : -1;
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }

    private static void Save(List<RankingEntry> entries)
    {
        RankingData data = new RankingData { Entries = entries };
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }
}