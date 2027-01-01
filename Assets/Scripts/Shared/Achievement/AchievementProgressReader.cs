using System;

// Read-only values for the menu. Unlocking and granting rewards are separate.
public static class AchievementProgressReader
{
    public static int GetCurrent(AchievementData definition, AchievementProgressData progress,
        HistoryData history, string today)
    {
        if (definition.target <= 0) return 0;
        AchievementProgress saved = progress.achievements.Find(entry => entry.id == definition.Id);
        if (saved != null && saved.unlocked) return definition.target;

        double current = 0;
        foreach (HistoryDay day in history.days)
        {
            switch (definition.achievementStatType)
            {
                case AchievementStatType.RunCountPerDay:
                    if (day.date == today) current += day.runs.Count;
                    break;
                case AchievementStatType.RunCountPerLifeTime:
                    current += day.runs.Count;
                    break;
                case AchievementStatType.Distance:
                case AchievementStatType.Coin:
                    foreach (HistoryRun run in day.runs)
                    {
                        double value = definition.achievementStatType == AchievementStatType.Distance
                            ? run.distance : run.coin;
                        current = definition.achievementType == AchievementType.SingleRun
                            ? Math.Max(current, value) : current + value;
                    }
                    break;
            }
        }

        // Lifetime totals may include older runs no longer kept in history.
        if (definition.achievementType == AchievementType.LifeTime)
        {
            switch (definition.achievementStatType)
            {
                case AchievementStatType.Distance: current = Math.Max(current, progress.statistics.totalDistance); break;
                case AchievementStatType.Coin: current = Math.Max(current, progress.statistics.totalCoins); break;
                case AchievementStatType.RunCountPerLifeTime: current = Math.Max(current, progress.statistics.totalRuns); break;
            }
        }

        // Truncate distance rather than showing 1000/1000 for 999.6 meters.
        return (int)Math.Min(Math.Max(current, 0), definition.target);
    }
}
