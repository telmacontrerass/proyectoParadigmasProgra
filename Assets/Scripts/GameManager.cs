using UnityEngine;

// Coordina el juego
public class GameManager : MonoBehaviour
{
    readonly MazeBuilder builder = new MazeBuilder();
    Maze maze;

    void Start()
    {
        maze = new Maze(Maze.TestLevel);
        builder.Build(maze);
        PlaceCamera();
        CreatePlayer();
    }

    void CreatePlayer()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Jugador";
        go.transform.localScale = Vector3.one * 0.6f;
        go.GetComponent<Renderer>().material.color = Color.blue;
        go.AddComponent<PlayerPiece>().Init(maze);
    }

    void PlaceCamera()
    {
        var cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = maze.Height / 2f + 2f;
        cam.transform.position = new Vector3((maze.Width - 1) / 2f, 20, -(maze.Height - 1) / 2f);
        cam.transform.rotation = Quaternion.Euler(90, 0, 0);
    }
}