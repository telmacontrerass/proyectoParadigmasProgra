using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    readonly MazeBuilder builder = new MazeBuilder();
    Maze maze;
    PlayerPiece player;
    int level, hits;
    bool completed;

    void Awake()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Jugador";
        go.transform.localScale = Vector3.one * 0.6f;
        go.GetComponent<Renderer>().material.color = Color.blue;
        player = go.AddComponent<PlayerPiece>();
    }

    void Start() => Load(0);

    void Load(int index)
    {
        level = index;
        hits = 0;
        completed = false;
        maze = new Maze(Maze.Levels[level]);
        builder.Build(maze);
        player.Init(maze);
        PlaceCamera();
    }

    void PlaceCamera()
    {
        var cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = maze.Height / 2f + 2f;
        cam.transform.position = new Vector3((maze.Width - 1) / 2f, 20, -(maze.Height - 1) / 2f);
        cam.transform.rotation = Quaternion.Euler(90, 0, 0);
    }

    void OnEnable()
    {
        GameEvents.WallHit += OnWallHit;
        GameEvents.WallHit += builder.Highlight;
        GameEvents.LevelCompleted += OnCompleted;
    }

    void OnDisable()
    {
        GameEvents.WallHit -= OnWallHit;
        GameEvents.WallHit -= builder.Highlight;
        GameEvents.LevelCompleted -= OnCompleted;
    }

    void OnWallHit(Vector2Int wall) => hits++;
    void OnCompleted() => completed = true;

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 220, 300));
        GUILayout.Box($"Nivel {level + 1} · Choques: {hits}");
        if (GUILayout.Button("Reiniciar")) Load(level);
        if (completed && GUILayout.Button("Siguiente nivel")) Load((level + 1) % Maze.Levels.Length);
        GUILayout.EndArea();
    }
}