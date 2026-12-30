using UnityEngine;

// '#' pared, '.' libre, 'S' salida, 'M' meta
public class Maze
{
    public static readonly Vector2Int[] Dirs =
        { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

    // Ordenados de difícil a fácil
    public static readonly string[][] Levels =
    {
        new[] {
            "#############",
            "#S....#.....#",
            "#.###.#.###.#",
            "#.#.......#.#",
            "#.#.##.##.#.#",
            "#.....#.....#",
            "###.#.#.#.###",
            "#...#...#...#",
            "#.#####.###.#",
            "#.......#..M#",
            "#############" },
        new[] {
            "###########",
            "#S..#.....#",
            "#.#.#.###.#",
            "#.#...#...#",
            "#.###.#.#.#",
            "#.....#.#.#",
            "###.###.#.#",
            "#.......#M#",
            "###########" },
        new[] {
            "#########",
            "#S......#",
            "#.###.#.#",
            "#.....#.#",
            "#.#.###.#",
            "#.#....M#",
            "#########" }
    };

    readonly string[] rows;
    public int Width => rows[0].Length;
    public int Height => rows.Length;
    public Vector2Int Start { get; private set; }
    public Vector2Int Goal { get; private set; }

    public Maze(string[] layout)
    {
        rows = layout;
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                if (rows[y][x] == 'S') Start = new Vector2Int(x, y);
                if (rows[y][x] == 'M') Goal = new Vector2Int(x, y);
            }
    }

    public bool IsWall(Vector2Int c) =>
        c.x < 0 || c.y < 0 || c.x >= Width || c.y >= Height || rows[c.y][c.x] == '#';

    public static Vector3 ToWorld(Vector2Int c, float h = 0f) => new Vector3(c.x, h, -c.y);
    public static Vector2Int ToCell(Vector3 p) =>
        new Vector2Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(-p.z));
}
