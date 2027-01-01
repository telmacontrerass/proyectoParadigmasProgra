using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] ArmController arm;

    readonly MazeBuilder builder = new MazeBuilder();
    readonly OperatingRoom room = new OperatingRoom();
    Maze maze;
    PlayerPiece player;
    PathRecorder recorder;
    PathView mine, shortest, safest, ai;
    int level, hits;
    bool completed, training;
    string aiMessage = "";

    void Awake()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Capsula";
        go.transform.localScale = Vector3.one * 0.35f;
        go.GetComponent<Renderer>().material.color = Color.blue;
        player = go.AddComponent<PlayerPiece>();

        mine = new PathView("MiCamino", new Color(0.6f, 0.2f, 0.9f), 0.55f);
        shortest = new PathView("Corto", Color.cyan, 0.45f);
        safest = new PathView("Seguro", Color.green, 0.5f);
        ai = new PathView("CaminoIA", Color.yellow, 0.6f);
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
        player.Frozen = false;
        recorder = new PathRecorder();
        mine.Hide(); shortest.Hide(); safest.Hide(); ai.Hide();
        PlaceCamera();
        ResetArm();
    }

    void ResetArm()
    {
        player.arm = arm;
        player.Init(maze);
        arm.Release();
        arm.PlaceTip(Maze.ToWorld(maze.Start, 1f));
        arm.Source = new KeyboardArmSource();
    }

    void PlaceCamera()
    {
        var cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = maze.Height / 2f + 2f;
        var center = new Vector3((maze.Width - 1) / 2f, 0, -(maze.Height - 1) / 2f);
        cam.transform.rotation = Quaternion.Euler(65, 0, 0); 
        cam.transform.position = center - cam.transform.forward * 20f;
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
        if (training) return; 
        completed = true;
        recorder.Record(player.transform.position);
        recorder.Save(level);
    }

    void LateUpdate()
    {
        if (!completed && !training) recorder.Record(player.transform.position);
    }

    IEnumerator Train()
    {
        training = true;
        player.Frozen = true;
        arm.Source = null;

        var agent = new QLearningAgent(maze);
        while (agent.Episodes < 2000)
        {
            for (int i = 0; i < 10; i++) agent.TrainEpisode();
            ai.Show(agent.LearnedPath());
            aiMessage = $"Intento {agent.Episodes} · Choques IA: {agent.Hits}";
            yield return null;
        }

        
        ResetArm();
        player.Frozen = false;
        var auto = new AutoArmSource { Target = arm.TipPosition };
        arm.Source = auto;
        yield return new WaitForSeconds(1f);
        arm.Grab();
        yield return new WaitUntil(() => arm.IsClosed);

        foreach (var cell in agent.LearnedPath())
        {
            auto.Target = Maze.ToWorld(cell);
            yield return new WaitUntil(() =>
                Vector3.Distance(player.transform.position, Maze.ToWorld(cell)) < 0.05f);
        }

        yield return new WaitForSeconds(1f);
        ResetArm();
        training = false;
    }

    GUIStyle style;

    Texture2D Rounded(float shade)
    {
        const int size = 32, radius = 11;
        var tex = new Texture2D(size, size);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float dx = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0);
                float dy = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0);
                float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
        tex.Apply();
        return tex;
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                border = new RectOffset(12, 12, 12, 12)
            };
            style.normal.background = Rounded(0.9f);
            style.hover.background = Rounded(1f);
            style.active.background = Rounded(0.7f);
        }

       
        var navy = new Color(0.08f, 0.16f, 0.24f);
        Panel(new Rect(Screen.width / 2f - 125, 6, 250, 28),
            $"Intervención {level + 1} · Lesiones: {hits}", navy);

        float y = Screen.height / 2f - 90;
        if (Button(ref y, "Mío", new Color(0.6f, 0.25f, 0.85f))) mine.Toggle(recorder.Cells);
        if (Button(ref y, "Corto", new Color(0.2f, 0.85f, 0.95f))) shortest.Toggle(AStar.Find(maze, new ShortestCost()));
        if (Button(ref y, "Seguro", new Color(0.25f, 0.85f, 0.4f))) safest.Toggle(AStar.Find(maze, new SafestCost()));

        GUI.enabled = !training;
        if (Button(ref y, "IA", new Color(1f, 0.85f, 0.2f))) StartCoroutine(Train());
        GUI.enabled = true;

        if (Button(ref y, "Reiniciar", Color.white)) Load(level);
        if (completed && Button(ref y, "Siguiente", Color.white)) Load((level + 1) % Maze.Levels.Length);

        if (aiMessage != "") Panel(new Rect(Screen.width / 2f - 140, 40, 280, 24), aiMessage, navy);
    }

    void Panel(Rect r, string text, Color color)
    {
        style.normal.textColor = Color.white;
        GUI.backgroundColor = color;
        GUI.Label(r, text, style);
        GUI.backgroundColor = Color.white;
    }

    bool Button(ref float y, string text, Color color)
    {
        var r = new Rect(8, y, 78, 26);
        y += 33;

    
        GUI.backgroundColor = new Color(0, 0, 0, 0.35f);
        GUI.Label(new Rect(r.x + 2, r.y + 3, r.width, r.height), "", style);

        style.normal.textColor = style.hover.textColor = style.active.textColor =
            color.grayscale < 0.5f ? Color.white : new Color(0.08f, 0.12f, 0.18f);
        GUI.backgroundColor = color;
        bool pressed = GUI.Button(r, text, style);
        GUI.backgroundColor = Color.white;
        return pressed;
    }
}