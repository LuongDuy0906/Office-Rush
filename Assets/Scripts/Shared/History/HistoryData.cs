using System;
using System.Collections.Generic;

[Serializable]
public class HistoryData
{
    public int schemaVersion = 1;
    public List<HistoryDay> days = new List<HistoryDay>();
}

[Serializable]
public class HistoryDay
{
    public string date;
    public int totalDayCoin;
    public float totalDayDistance;
    public List<HistoryRun> runs = new List<HistoryRun>();
}

[Serializable]
public class HistoryRun
{
    public string runId;
    public string timePlay;
    public int coin;
    public float distance;
    public List<HistoryItemUsed> itemUsed = new List<HistoryItemUsed>();
    public int totalItemUsed;
}

[Serializable]
public class HistoryItemUsed
{
    public string itemId;
    public int quantity;
}
