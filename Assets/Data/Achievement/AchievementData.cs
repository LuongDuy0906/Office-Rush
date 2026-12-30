using UnityEngine;

public enum AchievementType
{
    SingleRun,
    LifeTime
}

public enum AchievementStatType
{
    RunCountPerDay,
    RunCountPerLifeTime,
    Distance,
    Coin
}

[CreateAssetMenu(fileName = "Achievement", menuName = "Scriptable Objects/Achievement")]
public class AchievementData : ScriptableObject
{
    [SerializeField] private string id;
    public string Id => id;

#if UNITY_EDITOR
    // Binds the generated ID to this asset so duplicated assets get a new ID.
    [SerializeField, HideInInspector] private string idOwnerAssetGuid;
#endif
    public string title;
    public AchievementType achievementType;
    public string description;
    public AchievementStatType achievementStatType;
    public int target;
}
