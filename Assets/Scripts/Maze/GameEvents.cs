using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<Vector2Int> WallHit;

    public static void RaiseWallHit(Vector2Int wall) => WallHit?.Invoke(wall);
    public static event Action LevelCompleted;
    public static void RaiseLevelCompleted() => LevelCompleted?.Invoke();
}