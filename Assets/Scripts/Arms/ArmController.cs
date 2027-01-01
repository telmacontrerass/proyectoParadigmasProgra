using UnityEngine;
using UnityEngine.InputSystem;


public interface IArmSource
{
    Vector3 Step(Vector3 tip, float maxStep);
}

public class KeyboardArmSource : IArmSource
{
    public Vector3 Step(Vector3 tip, float maxStep)
    {
        var k = Keyboard.current;
        if (k == null) return Vector3.zero;
        float x = 0, z = 0;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1;
        return new Vector3(x, 0, z).normalized * maxStep;
    }
}

public class AutoArmSource : IArmSource
{
    public Vector3 Target;

    public Vector3 Step(Vector3 tip, float maxStep)
    {
        var goal = new Vector3(Target.x, tip.y, Target.z);
        return Vector3.MoveTowards(tip, goal, maxStep) - tip;
    }
}


public class ArmController : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    PinzaBasica pinza;
    public IArmSource Source;

    public Vector3 TipPosition => pinza.transform.position;
    public bool IsClosed => pinza.Estado == EstadoPinza.Cerrada;

    void Awake()
    {
        pinza = GetComponentInChildren<PinzaBasica>();
        
        foreach (var s in GetComponentsInChildren<ArmsPanMovement>()) s.enabled = false;
        foreach (var s in GetComponentsInChildren<ArmsMovement>()) s.enabled = false;
        foreach (var s in GetComponentsInChildren<ArmsRotation>()) s.enabled = false;
        
        foreach (var c in GetComponentsInChildren<Collider>())
            if (c.transform == pinza.transform || !c.transform.IsChildOf(pinza.transform)) c.enabled = false;
        gameObject.AddComponent<ArmVisual>().Init(pinza.transform);
    }

    void Update()
    {
        if (Source != null) transform.position += Source.Step(TipPosition, speed * Time.deltaTime);

        
        var k = Keyboard.current;
        if (k != null && Source is KeyboardArmSource)
        {
            float turn = (k.eKey.isPressed ? 1 : 0) - (k.qKey.isPressed ? 1 : 0);
            transform.RotateAround(TipPosition, Vector3.up, turn * 90f * Time.deltaTime);
        }

        
        bool open = pinza.Estado == EstadoPinza.Abierta || pinza.Estado == EstadoPinza.Abriendo;
        float y = Mathf.MoveTowards(TipPosition.y, open ? 1.4f : 0.25f, 1.5f * Time.deltaTime);
        transform.position += Vector3.up * (y - TipPosition.y);
    }

    public void PlaceTip(Vector3 p) => transform.position += p - TipPosition;
    public void Grab() => pinza.Cerrar();
    public void Release() => pinza.Abrir();
}