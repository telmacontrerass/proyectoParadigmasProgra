using System.Collections.Generic;
using UnityEngine;

public class QLearningAgent
{
    const float Alpha = 0.5f, Gamma = 0.95f;
    static readonly Vector2Int[] Dirs =
        { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

    readonly Maze maze;
    readonly float[,,] q;
    float epsilon = 1f; 

    public int Episodes { get; private set; }
    public int Hits { get; private set; }

    public QLearningAgent(Maze m)
    {
        maze = m;
        q = new float[m.Width, m.Height, 4];
    }

    public void TrainEpisode()
    {
        var s = maze.Start;
        for (int step = 0; step < 500 && s != maze.Goal; step++)
        {
            int a = Random.value < epsilon ? Random.Range(0, 4) : Best(s);
            var next = s + Dirs[a];
            float reward = -1f;
            if (maze.IsWall(next)) { reward = -10f; next = s; Hits++; } // penalización
            else if (next == maze.Goal) reward = 100f;

            float future = next == maze.Goal ? 0 : q[next.x, next.y, Best(next)];
            q[s.x, s.y, a] += Alpha * (reward + Gamma * future - q[s.x, s.y, a]);
            s = next;
        }
        Episodes++;
        epsilon = Mathf.Max(0.05f, epsilon * 0.995f);
    }

    int Best(Vector2Int s)
    {
        int best = 0;
        for (int a = 1; a < 4; a++)
            if (q[s.x, s.y, a] > q[s.x, s.y, best]) best = a;
        return best;
    }

    public List<Vector2Int> LearnedPath()
    {
        var path = new List<Vector2Int> { maze.Start };
        var s = maze.Start;
        for (int i = 0; i < maze.Width * maze.Height && s != maze.Goal; i++)
        {
            var next = s + Dirs[Best(s)];
            if (maze.IsWall(next)) break;
            s = next;
            path.Add(s);
        }
        return path;
    }
}