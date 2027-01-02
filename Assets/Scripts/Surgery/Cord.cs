using System;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Cord : MonoBehaviour
{
    [SerializeField] private Transform bodyPoint;
    [SerializeField] private Transform organPoint;
    [SerializeField] private float maxStretch = 1f;
    [SerializeField, Range(0f, 1f)] private float cutTension = 0.7f;
    [SerializeField] private float width = 0.05f;

    public bool IsCut { get; private set; }
    public Vector3 BodyPosition => bodyPoint.position;
    public Vector3 OrganPosition => organPoint.position;
    public float MaxLength { get; private set; }
    private float restLength;
    private LineRenderer line;

    public float Tension =>
        Mathf.InverseLerp(restLength, MaxLength, FlatDistance(BodyPosition, OrganPosition));

    public bool IsTense => Tension >= cutTension;

    
    public static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.positionCount = 2;
        line.startWidth = line.endWidth = width;

        restLength = FlatDistance(BodyPosition, OrganPosition);
        MaxLength = restLength + maxStretch;
    }

    private void LateUpdate()
    {
        if (IsCut) return;

        line.SetPosition(0, BodyPosition);
        line.SetPosition(1, OrganPosition);
        
        line.startColor = line.endColor = Color.Lerp(Color.white, Color.red, Tension);
    }

    public void Cut()
    {
        if (IsCut) return;

        IsCut = true;
        line.enabled = false;
    }
}
