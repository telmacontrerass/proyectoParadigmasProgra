using System.Collections.Generic;
using UnityEngine;

// Crea los objetos 3D del laberinto (patrón Factory)
public class MazeBuilder
{
    GameObject root;
    readonly Dictionary<Vector2Int, Renderer> walls = new Dictionary<Vector2Int, Renderer>();

    public void Build(Maze maze)
    {
        if (root) Object.Destroy(root);
        root = new GameObject("Nivel");
        walls.Clear();

        for (int y = 0; y < maze.Height; y++)
        {
            for (int x = 0; x < maze.Width; x++)
            {
                var c = new Vector2Int(x, y);
                Create(Maze.ToWorld(c, -0.6f), new Vector3(1, 0.2f, 1), new Color(0.85f, 0.85f, 0.85f));

                if (maze.IsWall(c))
                {
                    walls[c] = Create(Maze.ToWorld(c), Vector3.one, Color.gray);
                }
            }
        }

        Create(Maze.ToWorld(maze.Goal, -0.45f), new Vector3(0.8f, 0.15f, 0.8f), Color.red);
    }

    Renderer Create(Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(root.transform);
        go.transform.position = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        r.material.color = color;
        return r;
    }

    public void Highlight(Vector2Int wall)
    {
        if (walls.TryGetValue(wall, out var r)) r.material.color = new Color(1f, 0.4f, 0f);
    }
}