using System.Collections.Generic;
using UnityEngine;

public class PathView
{
    readonly LineRenderer line;
    readonly float height;

    public PathView(string name, Color color, float height)
    {
        line = new GameObject(name).AddComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = line.endColor = color;
        line.widthMultiplier = 0.15f;
        line.positionCount = 0;
        this.height = height;
    }

    public void Hide() => line.positionCount = 0;

    public void Toggle(List<Vector2Int> path)
    {
        if (line.positionCount > 0) Hide();
        else Show(path);
    }

    public void Show(List<Vector2Int> path)
    {
        line.positionCount = path.Count;
        for (int i = 0; i < path.Count; i++)
            line.SetPosition(i, Maze.ToWorld(path[i], height));
    }
}