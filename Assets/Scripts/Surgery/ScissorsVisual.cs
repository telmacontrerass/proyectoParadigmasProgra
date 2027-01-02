using UnityEngine;


public class ScissorsVisual : MonoBehaviour
{
    private PinzaBasica tweezers;
    private Transform scissors, bladeA, bladeB;
    private float angle = 28f;

    private void Start()
    {
        tweezers = GetComponentInChildren<PinzaBasica>();

        foreach (Renderer r in tweezers.GetComponentsInChildren<Renderer>())
            r.enabled = false;

        scissors = new GameObject("Scissors").transform;
        bladeA = CreateHalf(-1f);
        bladeB = CreateHalf(1f);
    }

    private void LateUpdate()
    {
        bool open = tweezers.Estado == EstadoPinza.Abierta || tweezers.Estado == EstadoPinza.Abriendo;
        angle = Mathf.MoveTowards(angle, open ? 28f : 3f, 120f * Time.deltaTime);


        Quaternion yaw = Quaternion.Euler(0f, tweezers.transform.eulerAngles.y, 0f);
        scissors.SetPositionAndRotation(tweezers.transform.position - yaw * Vector3.forward * 0.45f, yaw);

        bladeA.localRotation = Quaternion.Euler(0f, angle, 0f);
        bladeB.localRotation = Quaternion.Euler(0f, -angle, 0f);
    }

    private Transform CreateHalf(float side)
    {
        Transform half = new GameObject("Half").transform;
        half.SetParent(scissors, false);

        var steel = new Color(0.85f, 0.87f, 0.9f);
        var grip = new Color(0.1f, 0.35f, 0.8f);

        Part(half, PrimitiveType.Cube, new Vector3(0f, 0f, 0.28f), new Vector3(0.09f, 0.05f, 0.56f), steel);
        Part(half, PrimitiveType.Cube, new Vector3(side * 0.06f, 0f, -0.18f), new Vector3(0.07f, 0.05f, 0.36f), steel);


        Part(half, PrimitiveType.Cylinder, new Vector3(side * 0.12f, 0f, -0.46f), new Vector3(0.3f, 0.03f, 0.3f), grip);
        Part(half, PrimitiveType.Cylinder, new Vector3(side * 0.12f, 0.04f, -0.46f), new Vector3(0.16f, 0.03f, 0.16f), Color.black);
        return half;
    }

    private static void Part(Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
    }
}