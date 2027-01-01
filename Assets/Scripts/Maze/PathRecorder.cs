using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PathRecorder
{
    [System.Serializable] class Data { public List<Vector2Int> cells; }

    public readonly List<Vector2Int> Cells = new List<Vector2Int>();

    public void Record(Vector3 position)
    {
        var c = Maze.ToCell(position);
        if (Cells.Count == 0 || Cells[Cells.Count - 1] != c) Cells.Add(c);
    }

    public void Save(int level)
    {
        string file = Path.Combine(Application.persistentDataPath, $"camino_nivel{level + 1}.json");
        File.WriteAllText(file, JsonUtility.ToJson(new Data { cells = Cells }));
        Debug.Log("Camino guardado en " + file);
    }
}
