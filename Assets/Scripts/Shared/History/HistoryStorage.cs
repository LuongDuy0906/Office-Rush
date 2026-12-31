using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class HistoryStorage
{
    public static string FilePath => Path.Combine(Application.persistentDataPath, "history.json");

    public static void EnsureToday()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        try
        {
            EnsureDay(FilePath, today);
        }
        catch (Exception exception)
        {
            // Preserve an unreadable save instead of replacing it with empty history.
            Debug.LogError($"Cannot initialize history at '{FilePath}': {exception.Message}");
        }
    }

    public static void EnsureDay(string filePath, string date)
    {
        HistoryData history = Load(filePath);
        int previousDayCount = history.days.Count;
        GetOrCreateDay(history, date);

        // Save only when a new day was added.
        if (history.days.Count != previousDayCount)
            Save(filePath, history);
    }

    public static bool AddRun(HistoryRun run, DateTime finishedAt)
    {
        try
        {
            string date = finishedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return AddRun(FilePath, date, run);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Cannot save run history at '{FilePath}': {exception.Message}");
            return false;
        }
    }

    public static bool AddRun(string filePath, string date, HistoryRun run)
    {
        if (run == null || string.IsNullOrWhiteSpace(run.runId))
            throw new ArgumentException("A run must have a non-empty runId.", nameof(run));

        HistoryData history = Load(filePath);

        // Check all days: retrying the same run must never count it twice.
        if (history.days.Exists(day => day.runs.Exists(saved => saved.runId == run.runId)))
            return false;

        HistoryDay today = GetOrCreateDay(history, date);
        today.runs.Add(run);
        today.totalDayCoin += run.coin;
        today.totalDayDistance += run.distance;

        Save(filePath, history);
        return true;
    }

    private static HistoryDay GetOrCreateDay(HistoryData history, string date)
    {
        HistoryDay day = history.days.Find(saved => saved.date == date);
        if (day != null) return day;

        day = new HistoryDay { date = date };
        history.days.Add(day);
        return day;
    }

    private static HistoryData Load(string filePath)
    {
        if (!File.Exists(filePath)) return new HistoryData();

        string json = File.ReadAllText(filePath);
        var history = new HistoryData { schemaVersion = 0, days = null };
        JsonUtility.FromJsonOverwrite(json, history);
        if (history.schemaVersion != 1 || history.days == null ||
            history.days.Exists(day => day == null || string.IsNullOrEmpty(day.date) || day.runs == null))
        {
            throw new InvalidDataException("History has an invalid or unsupported format.");
        }

        return history;
    }

    private static void Save(string filePath, HistoryData history)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath));
        string temporaryPath = filePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonUtility.ToJson(history, true));

        if (File.Exists(filePath))
            File.Replace(temporaryPath, filePath, filePath + ".bak");
        else
            File.Move(temporaryPath, filePath);
    }
}
