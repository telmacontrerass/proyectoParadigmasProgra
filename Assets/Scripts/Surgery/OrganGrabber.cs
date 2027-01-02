using UnityEngine;

[RequireComponent(typeof(ArmController))]
public class OrganGrabber : MonoBehaviour
{
    [SerializeField] private Organ[] organs;
    [SerializeField] private float grabRadius = 0.8f;
    [SerializeField] private float slipDistance = 1f;
    [SerializeField] private float lowHeight = 0.5f;

    public Organ Held { get; private set; }
    private ArmController arm;
    private PinzaBasica tweezers;
    private Vector3 offset;

    private void Awake()
    {
        arm = GetComponent<ArmController>();
        tweezers = GetComponentInChildren<PinzaBasica>();
    }

    private bool Closing =>
        tweezers.Estado == EstadoPinza.Cerrando || tweezers.Estado == EstadoPinza.Cerrada;

    private void LateUpdate()
    {
        if (!Closing)
        {
            Drop();
            return;
        }

        if (Held == null)
        {
            if (arm.TipPosition.y <= lowHeight) TryGrab();
            return;
        }

        Vector3 target = arm.TipPosition + offset;
        Held.MoveTowards(target);

       
        if (Cord.FlatDistance(target, Held.transform.position) > slipDistance)
            Drop();
    }

    private Organ Nearest(out float distance)
    {
        Organ nearest = null;
        distance = float.MaxValue;

        foreach (Organ organ in organs)
        {
            if (organ.IsExtracted) continue;

            float d = Cord.FlatDistance(arm.TipPosition, organ.transform.position);
            if (d >= distance) continue;

            distance = d;
            nearest = organ;
        }

        return nearest;
    }

    private void TryGrab()
    {
        Organ organ = Nearest(out float distance);
        if (organ == null || distance > grabRadius) return;

        Held = organ;
        offset = organ.transform.position - arm.TipPosition;
        organ.Grab();
    }

    public void Drop()
    {
        if (Held == null) return;

        Held.Drop();
        Held = null;
    }

    public void Forget()
    {
        Held = null;
    }

    private void OnGUI()
    {
        Organ organ = Nearest(out float distance);
        if (organ == null) return;

        string status = Held != null ? "Holding " + Held.name : $"{organ.name} at {distance:F2}";
        GUI.Label(new Rect(20, Screen.height - 40, 900, 35),
            $"Tweezers: {tweezers.Estado} | Height: {arm.TipPosition.y:F2} | {status}");
    }
}