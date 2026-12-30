using System;
using UnityEditor;

public sealed class AchievementIdGenerator : AssetPostprocessor
{
    [InitializeOnLoadMethod]
    private static void ScheduleUpdate()
    {
        // Run after Unity finishes importing assets. Queue only one update.
        EditorApplication.delayCall -= UpdateIds;
        EditorApplication.delayCall += UpdateIds;
    }

    private static void OnPostprocessAllAssets(
        string[] importedAssets, string[] deletedAssets,
        string[] movedAssets, string[] movedFromAssetPaths)
    {
        foreach (string path in importedAssets)
        {
            if (!path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase)) continue;
            ScheduleUpdate();
            return;
        }

        if (movedAssets.Length > 0)
            ScheduleUpdate();
    }

    private static void UpdateIds()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        foreach (string assetGuid in AssetDatabase.FindAssets("t:AchievementData", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(assetGuid);
            var asset = AssetDatabase.LoadAssetAtPath<AchievementData>(path);
            if (asset == null) continue;

            var serialized = new SerializedObject(asset);
            SerializedProperty id = serialized.FindProperty("id");
            SerializedProperty owner = serialized.FindProperty("idOwnerAssetGuid");

            // Duplicate copies the old owner's GUID, so it needs a new ID.
            bool isCopy = !string.IsNullOrEmpty(owner.stringValue) &&
                owner.stringValue != assetGuid;
            if (isCopy || string.IsNullOrWhiteSpace(id.stringValue))
            {
                id.stringValue = Guid.NewGuid().ToString("N");
            }

            owner.stringValue = assetGuid;
            if (serialized.ApplyModifiedPropertiesWithoutUndo())
                AssetDatabase.SaveAssetIfDirty(asset);
        }
    }
}
