using System.Reflection;
using UnityEngine;

[DefaultExecutionOrder(100)]   
public class LeftCornerArm : MonoBehaviour
{
    private ArmVisual visual;
    private Transform tip, upper, forearm, elbowJoint;

    private void Start()
    {
        visual = GetComponent<ArmVisual>();
        tip = Read("tip");
        upper = Read("upper");
        forearm = Read("forearm");
        elbowJoint = Read("elbowJoint");
    }

    private void LateUpdate()
    {
        Camera cam = Camera.main;
        if (!cam || !tip) return;

        Vector3 shoulder = cam.ViewportToWorldPoint(new Vector3(-0.02f, -0.02f, 17f));
        Vector3 wrist = tip.position + Vector3.up * 1.1f;
        Vector3 elbow = Vector3.Lerp(wrist, shoulder, 0.5f) + Vector3.up;

        Segment(upper, shoulder, elbow, 0.6f);
        Segment(forearm, elbow, wrist, 0.35f);
        elbowJoint.position = elbow;
    }

    private Transform Read(string field)
    {
        return (Transform)typeof(ArmVisual)
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(visual);
    }

    private static void Segment(Transform t, Vector3 a, Vector3 b, float width)
    {
        t.position = (a + b) / 2f;
        t.rotation = Quaternion.FromToRotation(Vector3.up, b - a);
        t.localScale = new Vector3(width, (b - a).magnitude, width);
    }
}