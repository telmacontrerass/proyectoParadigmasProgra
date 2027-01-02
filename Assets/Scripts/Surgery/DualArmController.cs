using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class KeyArmSource : IArmSource
{
    private readonly Key left, right, back, forward;

    public KeyArmSource(Key left, Key right, Key back, Key forward)
    {
        this.left = left;
        this.right = right;
        this.back = back;
        this.forward = forward;
    }

    public Vector3 Step(Vector3 tip, float maxStep)
    {
        var k = Keyboard.current;
        if (k == null) return Vector3.zero;

        float x = 0, z = 0;
        if (k[left].isPressed) x -= 1;
        if (k[right].isPressed) x += 1;
        if (k[back].isPressed) z -= 1;
        if (k[forward].isPressed) z += 1;
        return new Vector3(x, 0, z).normalized * maxStep;
    }
}

public class DualArmController : MonoBehaviour
{
    [SerializeField] private ArmController grabArm;
    [SerializeField] private ArmController cutArm;
    [SerializeField] private float turnSpeed = 90f;

    private bool locked;

    private void Start()
    {
        grabArm.Source = new KeyArmSource(Key.A, Key.D, Key.S, Key.W);
        cutArm.Source = new KeyArmSource(Key.LeftArrow, Key.RightArrow, Key.DownArrow, Key.UpArrow);
    }

    private void Update()
    {
        var k = Keyboard.current;
        if (locked || k == null) return;

        Control(grabArm, k.qKey, k.eKey, k.fKey);
        Control(cutArm, k.nKey, k.mKey, k.enterKey);
    }

    public void Lock()
    {
        locked = true;
        grabArm.Source = null;
        cutArm.Source = null;
    }

    private void Control(ArmController arm, KeyControl turnLeft, KeyControl turnRight, KeyControl gripKey)
    {
        float turn = (turnRight.isPressed ? 1 : 0) - (turnLeft.isPressed ? 1 : 0);
        arm.transform.RotateAround(arm.TipPosition, Vector3.up, turn * turnSpeed * Time.deltaTime);

        if (!gripKey.wasPressedThisFrame) return;

        PinzaBasica tweezers = arm.GetComponentInChildren<PinzaBasica>();
        bool open = tweezers.Estado == EstadoPinza.Abierta || tweezers.Estado == EstadoPinza.Abriendo;

        if (open) tweezers.Cerrar();
        else tweezers.Abrir();
    }
}