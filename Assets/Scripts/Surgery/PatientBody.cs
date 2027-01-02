using UnityEngine;


public class PatientBody : MonoBehaviour
{
    private static readonly Color Skin = new Color(0.87f, 0.64f, 0.52f);
    private static readonly Color SkinShade = new Color(0.72f, 0.46f, 0.38f);
    private static readonly Color Hair = new Color(0.2f, 0.12f, 0.08f);
    private static readonly Color Drape = new Color(0.1f, 0.42f, 0.45f);
    private static readonly Color Flesh = new Color(0.62f, 0.14f, 0.14f);
    private static readonly Color Inside = new Color(0.28f, 0.02f, 0.04f);

    private void Start()
    {
        HidePlainShapes();

        Limb("Torso", new Vector3(0f, -0.2f, 0.6f), 8f, 3.6f, Skin);
        Limb("Hips", new Vector3(3.4f, -0.2f, 0.6f), 2.6f, 3.4f, Skin);
        Limb("Neck", new Vector3(-4.4f, -0.2f, 0.6f), 1.4f, 1f, SkinShade);
        Ball("Hair", new Vector3(-6f, -0.2f, 0.6f), new Vector3(1.9f, 0.5f, 2.1f), Hair);
        Ball("Head", new Vector3(-5.6f, -0.05f, 0.6f), new Vector3(1.9f, 0.5f, 1.7f), Skin);
        Ball("SurgicalCap", new Vector3(-6.2f, 0.05f, 0.6f), new Vector3(1.1f, 0.5f, 1.9f), Drape);

        Ball("EyeA", new Vector3(-5.6f, 0.2f, 0.95f), new Vector3(0.08f, 0.05f, 0.3f), Hair);
        Ball("EyeB", new Vector3(-5.6f, 0.2f, 0.25f), new Vector3(0.08f, 0.05f, 0.3f), Hair);
        Ball("Mask", new Vector3(-5f, 0.2f, 0.6f), new Vector3(0.65f, 0.25f, 0.85f), new Color(0.6f, 0.8f, 0.9f));

        Limb("ArmTop", new Vector3(-0.8f, -0.22f, 2.75f), 5.5f, 0.75f, Skin);
        Limb("ArmBottom", new Vector3(-0.8f, -0.22f, -1.55f), 5.5f, 0.75f, Skin);
        Limb("LegTop", new Vector3(5.6f, -0.2f, 1.35f), 4f, 1.3f, Skin);
        Limb("LegBottom", new Vector3(5.6f, -0.2f, -0.15f), 4f, 1.3f, Skin);


        Cube("ChestDrape", new Vector3(-3.75f, -0.08f, 0.6f), new Vector3(0.7f, 0.03f, 3.9f), Drape);
        Cube("LegDrape", new Vector3(5.6f, -0.08f, 0.6f), new Vector3(4.4f, 0.03f, 3.9f), Drape);

        for (int i = -1; i <= 1; i++)
            Incision(i * 2.5f);
    }

   
    private void Incision(float x)
    {
        Ball("SkinRim", new Vector3(x, -0.11f, 0.6f), new Vector3(2.15f, 0.08f, 2.25f), SkinShade);
        Ball("FleshRim", new Vector3(x, -0.095f, 0.6f), new Vector3(1.9f, 0.08f, 2.05f), Flesh);
        Ball("Cavity", new Vector3(x, -0.08f, 0.6f), new Vector3(1.6f, 0.08f, 1.8f), Inside);

        for (int i = 0; i < 7; i++)
        {
            float a = i * Mathf.PI * 2f / 7f;
            var position = new Vector3(x + Mathf.Cos(a) * 0.45f, -0.05f, 0.6f + Mathf.Sin(a) * 0.5f);
            Ball("Tissue", position, new Vector3(0.42f, 0.04f, 0.3f), Color.Lerp(Inside, Flesh, 0.5f));
        }
    }

    private void HidePlainShapes()
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r.name == "Skin" || r.name.EndsWith("Cavity")) r.enabled = false;
            if (r.name == "WoundEdge") r.material.color = new Color(0.5f, 0.09f, 0.1f);
        }
    }

    private void Limb(string name, Vector3 position, float length, float width, Color color)
    {
        Transform t = Create(PrimitiveType.Capsule, name, position, new Vector3(0.22f, length / 2f, width), color);
        t.rotation = Quaternion.Euler(0f, 0f, 90f);
    }

    private void Ball(string name, Vector3 position, Vector3 size, Color color)
    {
        Create(PrimitiveType.Sphere, name, position, size, color);
    }

    private void Cube(string name, Vector3 position, Vector3 size, Color color)
    {
        Create(PrimitiveType.Cube, name, position, size, color);
    }

    private Transform Create(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(transform, false);
        go.transform.position = position;
        go.transform.localScale = scale;

        Material material = go.GetComponent<Renderer>().material;
        material.color = color;
        material.SetFloat("_Smoothness", 0.25f);
        material.SetFloat("_Glossiness", 0.25f);
        return go.transform;
    }
}