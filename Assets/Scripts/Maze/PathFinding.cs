using System.Collections.Generic;
using UnityEngine;

// Strategy: cada estrategia define cuánto cuesta un paso
public interface IPathCost
{
    float Cost(Maze maze, Vector2Int next, bool turns);
}

public class ShortestCost : IPathCost
{
    public float Cost(Maze maze, Vector2Int next, bool turns) => 1f;
}

public class SafestCost : IPathCost
{
    public float Cost(Maze maze, Vector2Int next, bool turns)
    {
        float cost = 1f + (turns ? 2f : 0f);
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                if (maze.IsWall(next + new Vector2Int(x, y))) cost += 0.3f;
        return cost;
    }
}

public static class AStar
{
    static readonly Vector2Int[] Dirs =
        { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

    class Node { public Vector2Int cell; public int dir; public float g; public Node parent; }

    public static List<Vector2Int> Find(Maze maze, IPathCost strategy)
    {
        var open = new List<Node> { new Node { cell = maze.Start, dir = -1 } };
        var closed = new HashSet<(Vector2Int, int)>();
        while (open.Count > 0)
        {
            Node best = open[0];
            foreach (var n in open)
                if (n.g + H(maze, n) < best.g + H(maze, best)) best = n;
            open.Remove(best);

            if (best.cell == maze.Goal)
            {
                var path = new List<Vector2Int>();
                for (var n = best; n != null; n = n.parent) path.Insert(0, n.cell);
                return path;
            }
            if (!closed.Add((best.cell, best.dir))) continue;

            for (int d = 0; d < 4; d++)
            {
                var next = best.cell + Dirs[d];
                if (maze.IsWall(next)) continue;
                bool turns = best.dir >= 0 && best.dir != d;
                open.Add(new Node
                {
                    cell = next,
                    dir = d,
                    parent = best,
                    g = best.g + strategy.Cost(maze, next, turns)
                });
            }
        }
        return new List<Vector2Int>();
    }

    static float H(Maze m, Node n) =>
        Mathf.Abs(n.cell.x - m.Goal.x) + Mathf.Abs(n.cell.y - m.Goal.y);
}