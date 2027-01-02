using UnityEngine;

public class OrganModel : MonoBehaviour
{
    private Transform model;

    public void Build(string organName)
    {
        GetComponent<Renderer>().enabled = false;
        model = new GameObject(organName + "Model").transform;
        model.SetParent(transform.parent, false);
        model.position = transform.position;

        if (organName == "Liver") Liver();
        else if (organName == "Kidney") Kidney();
        else Stomach();
    }

    private void LateUpdate()
    {
        if (model) model.position = transform.position;
    }

    private void Liver()
    {
        var brown = new Color(0.42f, 0.13f, 0.09f);
        Ball(new Vector3(-0.14f, 0f, 0f), new Vector3(0.52f, 0.34f, 0.52f), brown);
        Ball(new Vector3(0.08f, 0f, 0.05f), new Vector3(0.46f, 0.28f, 0.4f), brown);
        Ball(new Vector3(0.28f, 0f, 0.1f), new Vector3(0.34f, 0.2f, 0.24f), brown);
        Tube(new Vector3(0.02f, 0.16f, 0.22f), new Vector3(0.06f, 0.15f, -0.14f), 0.025f, new Color(0.85f, 0.7f, 0.6f));
        Ball(new Vector3(-0.02f, 0.06f, -0.27f), new Vector3(0.15f, 0.16f, 0.23f), new Color(0.25f, 0.45f, 0.15f));
    }

    private void Kidney()
    {
        var red = new Color(0.5f, 0.1f, 0.12f);
        for (int i = 0; i <= 14; i++)
        {
            float a = Mathf.Lerp(-100f, 100f, i / 14f) * Mathf.Deg2Rad;
            var position = new Vector3(0.12f - Mathf.Cos(a) * 0.2f, 0f, Mathf.Sin(a) * 0.22f);
            Ball(position, new Vector3(0.28f, 0.26f, 0.26f), red);
        }
        Tube(new Vector3(0.02f, 0.06f, 0.04f), new Vector3(0.34f, 0.08f, 0.08f), 0.07f, new Color(0.8f, 0.1f, 0.1f));
        Tube(new Vector3(0.02f, 0.06f, -0.04f), new Vector3(0.34f, 0.08f, -0.05f), 0.07f, new Color(0.15f, 0.25f, 0.7f));
        Tube(new Vector3(0.04f, 0.04f, -0.08f), new Vector3(0.2f, 0.04f, -0.38f), 0.05f, new Color(0.9f, 0.75f, 0.45f));
        Ball(new Vector3(0.02f, 0.1f, 0.28f), new Vector3(0.22f, 0.12f, 0.14f), new Color(0.9f, 0.68f, 0.2f));
    }

    private void Stomach()
    {
        var pink = new Color(0.86f, 0.45f, 0.45f);
        Vector3[] path =
        {
            new Vector3(-0.14f, 0f, 0.38f), new Vector3(-0.08f, 0f, 0.24f), new Vector3(0.06f, 0f, 0.14f),
            new Vector3(0.08f, 0f, -0.04f), new Vector3(-0.04f, 0f, -0.18f), new Vector3(-0.2f, 0f, -0.2f),
            new Vector3(-0.34f, 0f, -0.13f)
        };
        float[] width = { 0.11f, 0.15f, 0.4f, 0.38f, 0.28f, 0.18f, 0.11f };

        for (int i = 0; i < path.Length - 1; i++)
            for (int j = 0; j < 5; j++)
            {
                float t = j / 5f;
                Ball(Vector3.Lerp(path[i], path[i + 1], t),
                    Vector3.one * Mathf.Lerp(width[i], width[i + 1], t), pink);
            }

        var vessel = new Color(0.65f, 0.1f, 0.15f);
        Tube(new Vector3(0.02f, 0.2f, 0.16f), new Vector3(0.1f, 0.2f, -0.02f), 0.025f, vessel);
        Tube(new Vector3(0.1f, 0.2f, -0.02f), new Vector3(-0.04f, 0.18f, -0.18f), 0.025f, vessel);
    }

    private void Ball(Vector3 position, Vector3 size, Color color)
    {
        Transform t = Create(PrimitiveType.Sphere, color);
        t.localPosition = position;
        t.localScale = size;
    }

    private void Tube(Vector3 a, Vector3 b, float width, Color color)
    {
        Transform t = Create(PrimitiveType.Capsule, color);
        t.localPosition = (a + b) / 2f;
        t.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
        t.localScale = new Vector3(width, (b - a).magnitude / 2f, width);
    }

    private Transform Create(PrimitiveType type, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(model, false);

        Material material = go.GetComponent<Renderer>().material;
        material.color = color;
        material.SetFloat("_Smoothness", 0.7f);  
        material.SetFloat("_Glossiness", 0.7f);
        return go.transform;
    }
}