using System;
using UnityEngine;

public class Organ : MonoBehaviour
{
    [SerializeField] private Cord cord;
    [SerializeField] private Transform attachPoint;

    public event Action<Organ> Extracted;

    public Cord Cord => cord;
    public bool IsHeld { get; private set; }
    public bool IsExtracted { get; private set; }
    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    public void Grab()
    {
        IsHeld = true;
    }

    public void Drop()
    {
        IsHeld = false;
        if (!IsExtracted && !cord.IsCut) transform.position = startPosition;
    }

    public void MoveTowards(Vector3 target)
    {
        target.y = transform.position.y;

        if (!cord.IsCut)
        {
            Vector3 offset = attachPoint.position - transform.position;
            Vector3 stretch = target + offset - cord.BodyPosition;
            stretch.y = 0f;
            stretch = Vector3.ClampMagnitude(stretch, cord.MaxLength);
            Vector3 limited = cord.BodyPosition + stretch - offset;
            target = new Vector3(limited.x, target.y, limited.z);
        }

        transform.position = target;
    }

    public void Extract(Vector3 basketPosition)
    {
        IsExtracted = true;
        IsHeld = false;
        transform.position = basketPosition;
        Extracted?.Invoke(this);
    }
}