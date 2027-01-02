using UnityEngine;

public class OrganBasket : MonoBehaviour
{
    private Organ organ;
    private ArmController arm;
    private float radius;

    public void Init(Organ target, ArmController grabArm, float size, Color color)
    {
        organ = target;
        arm = grabArm;
        radius = size;

        Part(PrimitiveType.Cylinder, Vector3.zero, new Vector3(size * 2f, 0.02f, size * 2f),
            new Color(0.55f, 0.36f, 0.18f));

        for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.PI * 2f / 24f;
            var position = new Vector3(Mathf.Cos(a) * size, 0.08f, Mathf.Sin(a) * size);
            Part(PrimitiveType.Sphere, position, Vector3.one * size * 0.28f,
                i % 2 == 0 ? color : new Color(0.7f, 0.5f, 0.25f));
        }
    }

    private void Update()
    {
        if (organ.IsExtracted || organ.IsHeld || !organ.Cord.IsCut) return;
        if (Cord.FlatDistance(organ.transform.position, transform.position) > radius) return;

        if (arm.TipPosition.y < 1.3f) return;

        organ.Extract(transform.position + Vector3.up * 0.2f);
    }

    private void OnGUI()
    {
        if (!Camera.main) return;

        float scale = Screen.height / 720f;
        Vector3 p = Camera.main.WorldToScreenPoint(transform.position + Vector3.back * (radius + 0.25f));
        var rect = new Rect(p.x / scale - 42, (Screen.height - p.y) / scale - 11, 84, 22);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        Color back = organ.IsExtracted ? new Color(0.1f, 0.55f, 0.35f, 0.9f) : new Color(0.05f, 0.1f, 0.14f, 0.75f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, back, 0f, 11f);

        var style = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter };
        GUI.Label(rect, organ.IsExtracted ? "\u2713 " + organ.name : organ.name, style);
    }

    private void Part(PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(transform, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
    }
}