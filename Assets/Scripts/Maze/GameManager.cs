using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    readonly MazeBuilder builder = new MazeBuilder();
    Maze maze;
    PlayerPiece player;
    int level, hits;
    bool completed;
    PathRecorder recorder;
    PathView mine, shortest, safest;

    void Awake()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Jugador";
        go.transform.localScale = Vector3.one * 0.6f;
        go.GetComponent<Renderer>().material.color = Color.blue;
        player = go.AddComponent<PlayerPiece>();
        mine = new PathView("MiCamino", Color.purple, 0.55f);
        shortest = new PathView("Corto", Color.lightBlue, 0.45f);
        safest = new PathView("Seguro", Color.green, 0.5f);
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
        recorder = new PathRecorder();
        mine.Hide();
        shortest.Hide();
        safest.Hide();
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
    void OnCompleted()
    {
        completed = true;
        recorder.Record(player.transform.position);
        recorder.Save(level);
    }

    void LateUpdate()
    {
        if (!completed) recorder.Record(player.transform.position);
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 220, 300));
        GUILayout.Box($"Nivel {level + 1} · Choques: {hits}");
        if (GUILayout.Button("Mi camino (morado)")) mine.Toggle(recorder.Cells);
        if (GUILayout.Button("Camino más corto (azul claro)"))
            shortest.Toggle(AStar.Find(maze, new ShortestCost()));
        if (GUILayout.Button("Camino más seguro (verde)"))
            safest.Toggle(AStar.Find(maze, new SafestCost()));
        if (GUILayout.Button("Reiniciar")) Load(level);
        if (completed && GUILayout.Button("Siguiente nivel")) Load((level + 1) % Maze.Levels.Length);
        GUILayout.EndArea();
    }
}