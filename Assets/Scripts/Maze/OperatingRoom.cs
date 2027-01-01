using UnityEngine;

// Decorado: suelo, mesa, instrumental y monitor
public class OperatingRoom
{
    GameObject root;

    public void Build(Maze maze)
    {
        if (root) Object.Destroy(root);
        root = new GameObject("Quirofano");

        float w = maze.Width, h = maze.Height;
        float cx = (w - 1) / 2f, cz = -(h - 1) / 2f;

        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.55f, 0.68f, 0.7f);

        // Baldosas
        for (int x = -16; x <= 16; x += 2)
            for (int z = -12; z <= 12; z += 2)
                Box(cx + x, -2f, cz + z, 1.95f, 0.1f, 1.95f, new Color(0.7f, 0.8f, 0.82f));

        // Mesa y paño quirúrgico
        Box(cx, -1.2f, cz, w + 3.4f, 0.4f, h + 2.4f, new Color(0.6f, 0.63f, 0.66f));
        Box(cx, -0.9f, cz, w + 2.6f, 0.2f, h + 1.6f, new Color(0.1f, 0.45f, 0.42f));

        // Bandeja con instrumental
        float tx = cx + w / 2f + 3f;
        Box(tx, -0.8f, cz + 2f, 2f, 0.2f, 4f, new Color(0.75f, 0.77f, 0.8f));
        for (int i = 0; i < 3; i++)
        {
            float ix = tx - 0.5f + i * 0.5f;
            Box(ix, -0.6f, cz + 1.6f, 0.12f, 0.1f, 2.4f, new Color(0.35f, 0.37f, 0.4f));
            Box(ix, -0.6f, cz + 3.2f, 0.25f, 0.1f, 0.8f, new Color(0.9f, 0.9f, 0.95f));
        }

        // Monitor de constantes
        Box(tx, -0.7f, cz - 2f, 2.4f, 0.2f, 2f, new Color(0.08f, 0.1f, 0.12f));
        var line = new GameObject("Pulso").AddComponent<LineRenderer>();
        line.transform.SetParent(root.transform);
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = line.endColor = Color.green;
        line.widthMultiplier = 0.08f;
        float[] beat = { 0, 0, 0.2f, -0.2f, 0.7f, -0.4f, 0, 0, 0.15f, 0 };
        line.positionCount = beat.Length;
        for (int i = 0; i < beat.Length; i++)
            line.SetPosition(i, new Vector3(tx - 1f + i * 0.22f, -0.5f, cz - 2f + beat[i]));
    }

    void Box(float x, float y, float z, float sx, float sy, float sz, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(root.transform);
        go.transform.position = new Vector3(x, y, z);
        go.transform.localScale = new Vector3(sx, sy, sz);
        go.GetComponent<Renderer>().material.color = color;
    }
}