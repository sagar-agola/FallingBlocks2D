using UnityEngine;

public static class DifficultyManager
{
    private static readonly float secondsToMaxDifficulty = 60;

    public static float GetCurrentDifficultyPercentage()
    {
        return Mathf.Clamp01(Time.timeSinceLevelLoad / secondsToMaxDifficulty);
    }
}
