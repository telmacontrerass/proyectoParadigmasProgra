using UnityEngine;

[RequireComponent(typeof(ArmController))]
public class CordCutter : MonoBehaviour
{
    [SerializeField] private Cord[] cords;
    [SerializeField] private float reach = 0.45f;
    [SerializeField] private float lowHeight = 0.5f;
    [SerializeField] private float minTension = 0.4f;

    private ArmController arm;
    private PinzaBasica tweezers;
    private bool wasCutting;
    private string lastResult = "Press Enter over a tense cord";

    private void Awake()
    {
        arm = GetComponent<ArmController>();
        tweezers = GetComponentInChildren<PinzaBasica>();
    }

    private void LateUpdate()
    {
        bool closing = tweezers.Estado == EstadoPinza.Cerrando || tweezers.Estado == EstadoPinza.Cerrada;
        bool cutting = closing && arm.TipPosition.y <= lowHeight;

        // One attempt each time the scissors close down
        if (cutting && !wasCutting) TryCut();
        wasCutting = cutting;
    }

    private void TryCut()
    {
        Cord cord = Nearest(out float distance);
        if (cord == null) return;

        if (distance > reach)
            lastResult = $"Too far from the cord ({distance:F2})";
        else if (cord.Tension < minTension)
            lastResult = $"Cord not tense ({cord.Tension:P0}): pull more with the grab arm";
        else
        {
            cord.Cut();
            lastResult = "Cut!";
        }
    }

    private Cord Nearest(out float distance)
    {
        Cord nearest = null;
        distance = float.MaxValue;

        foreach (Cord cord in cords)
        {
            if (cord.IsCut) continue;

            float d = DistanceToSegment(arm.TipPosition, cord.BodyPosition, cord.OrganPosition);
            if (d >= distance) continue;

            distance = d;
            nearest = cord;
        }

        return nearest;
    }

    private static float DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        p.y = a.y = b.y = 0f;
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 0.0001f));
        return Vector3.Distance(p, a + ab * t);
    }

    private void OnGUI()
    {
        Cord cord = Nearest(out float distance);
        string status = cord == null ? "" : $"distance {distance:F2}, tension {cord.Tension:P0}";

        GUI.Label(new Rect(20, Screen.height - 75, 1100, 35),
            $"Scissors: {tweezers.Estado} | {status} | {lastResult}");
    }
}