using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class AchievementProgressStorage
{
    public static string FilePath => Path.Combine(Application.persistentDataPath, "achievement_progress.json");

    public static void EnsureInitialized(IEnumerable<AchievementData> definitions)
    {
        try
        {
            var ids = new List<string>();
            foreach (AchievementData definition in definitions)
            {
                if (definition == null)
                    throw new InvalidDataException("An achievement reference is missing in HomeMenu.");
                ids.Add(definition.Id);
            }

            EnsureRecords(FilePath, ids);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Cannot initialize achievement progress at '{FilePath}': {exception.Message}");
        }
    }

    public static void EnsureRecords(string filePath, IEnumerable<string> achievementIds)
    {
        // Validate first so a missing or duplicated ID cannot create a partial save.
        var definitionIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (string id in achievementIds)
        {
            if (string.IsNullOrWhiteSpace(id) || !definitionIds.Add(id))
                throw new InvalidDataException("Achievement IDs must be non-empty and unique.");
        }

        bool changed = !File.Exists(filePath);
        AchievementProgressData progress = Load(filePath);
        foreach (string id in definitionIds)
        {
            if (progress.achievements.Exists(entry => entry.id == id)) continue;
            progress.achievements.Add(new AchievementProgress { id = id });
            changed = true;
        }

        if (changed) Save(filePath, progress);
    }

    public static AchievementProgressData Load(string filePath)
    {
        if (!File.Exists(filePath)) return new AchievementProgressData();

        var progress = new AchievementProgressData { schemaVersion = 0, statistics = null, achievements = null };
        JsonUtility.FromJsonOverwrite(File.ReadAllText(filePath), progress);
        if (progress.schemaVersion != 1 || progress.statistics == null || progress.achievements == null)
            throw new InvalidDataException("Achievement progress has an invalid or unsupported format.");

        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (AchievementProgress entry in progress.achievements)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.id) || !ids.Add(entry.id))
                throw new InvalidDataException("Saved achievement IDs must be non-empty and unique.");
        }

        return progress;
    }

    private static void Save(string filePath, AchievementProgressData progress)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath));
        string temporaryPath = filePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonUtility.ToJson(progress, true));

        if (File.Exists(filePath))
            File.Replace(temporaryPath, filePath, filePath + ".bak");
        else
            File.Move(temporaryPath, filePath);
    }
}
