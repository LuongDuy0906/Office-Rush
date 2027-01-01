using System;
using System.Collections.Generic;

[Serializable]
public class AchievementProgressData
{
    public int schemaVersion = 1;
    public AchievementStatistics statistics = new AchievementStatistics();
    public List<AchievementProgress> achievements = new List<AchievementProgress>();
}

[Serializable]
public class AchievementStatistics
{
    public float totalDistance;
    public int totalCoins;
    public int totalRuns;
}

[Serializable]
public class AchievementProgress
{
    public string id;
    public bool unlocked;
    public bool rewardClaimed;
}
