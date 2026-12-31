using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    readonly MazeBuilder builder = new MazeBuilder();
    readonly OperatingRoom room = new OperatingRoom();
    Maze maze;
    PlayerPiece player;
    PathRecorder recorder;
    PathView mine, shortest, safest, ai;
    GameObject aiPiece;
    int level, hits;
    bool completed, training;
    string aiMessage = "";

    void Awake()
    {
        player = CreatePiece("Jugador", Color.blue).AddComponent<PlayerPiece>();
        aiPiece = CreatePiece("IA", Color.yellow);
        mine = new PathView("MiCamino", new Color(0.6f, 0.2f, 0.9f), 0.55f);
        shortest = new PathView("Corto", Color.cyan, 0.45f);
        safest = new PathView("Seguro", Color.green, 0.5f);
        ai = new PathView("CaminoIA", Color.yellow, 0.6f);
    }

    GameObject CreatePiece(string name, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.localScale = Vector3.one * 0.6f;
        go.GetComponent<Renderer>().material.color = color;
        return go;
    }

    void Start() => Load(0);

    void Load(int index)
    {
        StopAllCoroutines();
        level = index;
        hits = 0;
        completed = training = false;
        aiMessage = "";
        maze = new Maze(Maze.Levels[level]);
        builder.Build(maze);
        room.Build(maze);
        player.Init(maze);
        player.Frozen = false;
        aiPiece.SetActive(false);
        recorder = new PathRecorder();
        mine.Hide(); shortest.Hide(); safest.Hide(); ai.Hide();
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

    IEnumerator Train()
    {
        training = true;
        player.Frozen = true;
        aiPiece.SetActive(true);
        aiPiece.transform.position = Maze.ToWorld(maze.Start);

        var agent = new QLearningAgent(maze);
        while (agent.Episodes < 2000)
        {
            for (int i = 0; i < 10; i++) agent.TrainEpisode();
            ai.Show(agent.LearnedPath());
            aiMessage = $"Intento {agent.Episodes} · Choques IA: {agent.Hits}";
            yield return null;
        }

        foreach (var cell in agent.LearnedPath())
        {
            aiPiece.transform.position = Maze.ToWorld(cell);
            yield return new WaitForSeconds(0.15f);
        }
        training = false;
        player.Frozen = false;
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 240, 320));
        GUILayout.Box($"Intervención {level + 1} · Lesiones: {hits}\nLleva la cápsula hasta el tumor");
        if (GUILayout.Button("Mi camino (morado)")) mine.Toggle(recorder.Cells);
        if (GUILayout.Button("Camino más corto (azul claro)"))
            shortest.Toggle(AStar.Find(maze, new ShortestCost()));
        if (GUILayout.Button("Camino más seguro (verde)"))
            safest.Toggle(AStar.Find(maze, new SafestCost()));
        GUI.enabled = !training;
        if (GUILayout.Button("Entrenar IA (amarillo)")) StartCoroutine(Train());
        GUI.enabled = true;
        if (GUILayout.Button("Reiniciar")) Load(level);
        if (completed && GUILayout.Button("Siguiente nivel")) Load((level + 1) % Maze.Levels.Length);
        if (aiMessage != "") GUILayout.Box(aiMessage);
        GUILayout.EndArea();
    }
}