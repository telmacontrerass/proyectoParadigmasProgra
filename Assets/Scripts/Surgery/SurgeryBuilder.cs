using System.Reflection;
using UnityEngine;

public class SurgeryBuilder : MonoBehaviour
{
    [SerializeField] private ArmController armPrefab;

    private Transform root;

    private void Awake()
    {
        if (armPrefab == null)
        {
            Debug.LogError("SurgeryBuilder: drag the arm prefab into 'Arm Prefab'.");
            return;
        }

        SetupCamera();

        int level = LevelController.Current - 1;
        int lives = new[] { 5, 4, 3 }[level];
        float time = new[] { 180f, 130f, 100f }[level];
        float tension = new[] { 0.4f, 0.55f, 0.65f }[level];
        float basketSize = new[] { 0.8f, 0.65f, 0.55f }[level];
        float halfWidth = new[] { 0.9f, 0.82f, 0.74f }[level];
        float pulse = new[] { 0f, 0.04f, 0.08f }[level];
        int[] basketSlot = level < 2 ? new[] { 0, 1, 2 } : new[] { 2, 0, 1 };

        root = new GameObject("SurgeryScene").transform;
        root.gameObject.SetActive(false);

        Box("Table", new Vector3(0, -0.4f, 0), new Vector3(18, 0.2f, 11), new Color(0.35f, 0.37f, 0.4f));
        Box("Sheet", new Vector3(0, -0.25f, 0), new Vector3(13, 0.1f, 9), new Color(0.15f, 0.5f, 0.4f));
        Box("Skin", new Vector3(0, -0.15f, 0.6f), new Vector3(8.4f, 0.1f, 3.2f), new Color(0.9f, 0.68f, 0.55f));

        var gameManager = Child("GameManager", Vector3.zero).gameObject;
        var arms = gameManager.AddComponent<DualArmController>();
        var manager = gameManager.AddComponent<SurgeryManager>();
        var feedback = gameManager.AddComponent<SurgeryFeedback>();

        string[] names = { "Liver", "Kidney", "Stomach" };
        Color[] colors =
        {
            new Color(0.45f, 0.18f, 0.12f),
            new Color(0.65f, 0.1f, 0.2f),
            new Color(0.95f, 0.5f, 0.55f)
        };

        var organs = new Organ[names.Length];
        var cords = new Cord[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            float x = (i - 1) * 2.5f;
            var position = new Vector3(x, 0.25f, 0.5f);

            Box(names[i] + "Cavity", new Vector3(x, -0.08f, 0.6f), new Vector3(1.7f, 0.05f, 1.8f),
                new Color(0.35f, 0.03f, 0.05f));

            Wall(new Vector3(x - halfWidth, 0.25f, 0.6f), new Vector3(0.12f, 0.5f, 1.8f), pulse);
            Wall(new Vector3(x + halfWidth, 0.25f, 0.6f), new Vector3(0.12f, 0.5f, 1.8f), pulse);
            Wall(new Vector3(x, 0.25f, 1.55f), new Vector3(halfWidth * 2f + 0.12f, 0.5f, 0.12f), 0f);

            GameObject organObject = Primitive(PrimitiveType.Sphere, names[i], position,
                new Vector3(0.7f, 0.4f, 0.55f), colors[i]);

            Transform attach = Child("AttachPoint", position + new Vector3(0, 0, 0.3f));
            attach.SetParent(organObject.transform, true);
            Transform body = Child(names[i] + "BodyPoint", position + new Vector3(0, 0, 0.7f));

            cords[i] = Child(names[i] + "Cord", Vector3.zero).gameObject.AddComponent<Cord>();
            Set(cords[i], "bodyPoint", body);
            Set(cords[i], "organPoint", attach);

            organs[i] = organObject.AddComponent<Organ>();
            Set(organs[i], "cord", cords[i]);
            Set(organs[i], "attachPoint", attach);
            AddDetector(organObject, manager, 0.35f);
        }

        ArmController grabArm = CreateArm("GrabArm", new Vector3(3f, 1.4f, -2.5f), manager);
        ArmController cutArm = CreateArm("CutArm", new Vector3(-3f, 1.4f, -2.5f), manager);
        cutArm.gameObject.AddComponent<LeftCornerArm>();

        var grabber = grabArm.gameObject.AddComponent<OrganGrabber>();
        Set(grabber, "organs", organs);
        Set(cutArm.gameObject.AddComponent<CordCutter>(), "cords", cords);

        Set(arms, "grabArm", grabArm);
        Set(arms, "cutArm", cutArm);
        Set(manager, "arms", arms);
        Set(manager, "organs", organs);
        Set(feedback, "manager", manager);
        Set(manager, "lives", lives);
        Set(manager, "timeLeft", time);
        Set(cutArm.GetComponent<CordCutter>(), "minTension", tension);

        for (int i = 0; i < organs.Length; i++)
        {
            Transform basket = Child(names[i] + "Basket", new Vector3((basketSlot[i] - 1) * 1.8f, -0.1f, -3f));
            basket.gameObject.AddComponent<OrganBasket>().Init(organs[i], grabArm, basketSize, colors[i]);
        }

        root.gameObject.SetActive(true);

        for (int i = 0; i < organs.Length; i++)
            organs[i].gameObject.AddComponent<OrganModel>().Build(names[i]);

        root.gameObject.AddComponent<PatientBody>();
        cutArm.gameObject.AddComponent<ScissorsVisual>();
        gameManager.AddComponent<LevelController>().Init(manager);
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }

        cam.transform.SetPositionAndRotation(new Vector3(0, 18, -0.5f), Quaternion.Euler(90, 0, 0));
        cam.orthographic = true;
        cam.orthographicSize = 4.5f;

        if (FindObjectOfType<Light>() == null)
        {
            var light = new GameObject("Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(60, -30, 0);
        }
    }

    private ArmController CreateArm(string name, Vector3 tipPosition, SurgeryManager manager)
    {
        ArmController arm = Instantiate(armPrefab, root);
        arm.name = name;

        PinzaBasica tweezers = arm.GetComponentInChildren<PinzaBasica>(true);
        arm.transform.position += tipPosition - tweezers.transform.position;
        AddDetector(tweezers.gameObject, manager, 0.1f);
        return arm;
    }

    private static void AddDetector(GameObject target, SurgeryManager manager, float radius)
    {
        var detector = target.AddComponent<EdgeDetector>();
        Set(detector, "manager", manager);
        Set(detector, "radius", radius);
    }

    private Transform Child(string name, Vector3 position)
    {
        var go = new GameObject(name);
        go.transform.position = position;
        go.transform.SetParent(root, true);
        return go.transform;
    }

    private GameObject Primitive(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(root);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
        return go;
    }

    private GameObject Box(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject go = Primitive(PrimitiveType.Cube, name, position, scale, color);
        Destroy(go.GetComponent<Collider>());
        return go;
    }

    private void Wall(Vector3 position, Vector3 scale, float pulse)
    {
        GameObject wall = Primitive(PrimitiveType.Cube, "WoundEdge", position, scale,
            new Color(0.75f, 0.25f, 0.25f));
        wall.GetComponent<Collider>().isTrigger = true;
        wall.AddComponent<WoundEdge>();
        wall.AddComponent<Heartbeat>().Init(pulse);
    }

    private static void Set(object target, string field, object value)
    {
        target.GetType()
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(target, value);
    }
}