using UnityEngine;


public class ArmVisual : MonoBehaviour
{
    static readonly Color Steel = new Color(0.75f, 0.78f, 0.82f);
    static readonly Color Dark = new Color(0.15f, 0.17f, 0.2f);
    static readonly Color White = new Color(0.93f, 0.94f, 0.96f);

    Transform tip, hand, upper, forearm, rod, elbowJoint, wristJoint;

    public void Init(Transform pinza)
    {
        tip = pinza;
        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            bool finger = r.transform != pinza && r.transform.IsChildOf(pinza);
            if (finger) Paint(r, Steel);
            else r.enabled = false;
        }

        upper = Cube(White);
        forearm = Cube(Steel);
        rod = Cube(Steel);
        hand = Cube(Dark);
        elbowJoint = Cube(Dark);
        wristJoint = Cube(Dark);
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (!cam || !tip) return;

        
        Vector3 shoulder = cam.ViewportToWorldPoint(new Vector3(1.02f, -0.02f, 17f));
        Vector3 wrist = tip.position + Vector3.up * 1.1f;
        Vector3 elbow = Vector3.Lerp(wrist, shoulder, 0.5f) + Vector3.up * 1f;

        Segment(upper, shoulder, elbow, 0.6f);
        Segment(forearm, elbow, wrist, 0.35f);
        Segment(rod, wrist, tip.position + Vector3.up * 0.25f, 0.18f);

        elbowJoint.position = elbow;
        elbowJoint.localScale = Vector3.one * 0.7f;
        wristJoint.position = wrist;
        wristJoint.localScale = Vector3.one * 0.4f;

        
        hand.position = tip.position + Vector3.up * 0.25f;
        hand.rotation = tip.rotation;
        hand.localScale = new Vector3(0.75f, 0.15f, 0.25f);
    }

    void Segment(Transform t, Vector3 a, Vector3 b, float width)
    {
        t.position = (a + b) / 2f;
        t.rotation = Quaternion.FromToRotation(Vector3.up, b - a);
        t.localScale = new Vector3(width, (b - a).magnitude, width);
    }

    Transform Cube(Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(go.GetComponent<Collider>());
        Paint(go.GetComponent<Renderer>(), color);
        return go.transform;
    }

    static void Paint(Renderer r, Color color)
    {
        r.material.color = color;
        r.material.SetFloat("_Metallic", 0.5f);
        r.material.SetFloat("_Smoothness", 0.6f);
    }
}