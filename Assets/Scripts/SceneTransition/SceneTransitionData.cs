using UnityEngine;

public static class SceneTransitionData
{
    private static string targetSpawnId;
    private static bool hasTarget;

    public static void SetTargetSpawn(string spawnId)
    {
        targetSpawnId = spawnId;
        hasTarget = true;
    }

    public static string ConsumeTargetSpawn()
    {
        if (!hasTarget) return null;
        hasTarget = false;
        return targetSpawnId;
    }
}