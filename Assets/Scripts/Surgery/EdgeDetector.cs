using UnityEngine;

public class EdgeDetector : MonoBehaviour
{
    [SerializeField] private SurgeryManager manager;
    [SerializeField] private float radius = 0.1f;

    private Organ organ;
    private bool touching;

    private void Awake()
    {
        organ = GetComponent<Organ>();
    }

    private void LateUpdate()
    {
        // An organ only counts while it is held
        if (organ != null && !organ.IsHeld)
        {
            touching = false;
            return;
        }

        bool now = IsTouchingEdge();
        if (now && !touching) manager.RegisterMistake();
        touching = now;
    }

    private bool IsTouchingEdge()
    {
        Collider[] nearby = Physics.OverlapSphere(
            transform.position, radius, ~0, QueryTriggerInteraction.Collide);

        foreach (Collider c in nearby)
            if (c.GetComponentInParent<WoundEdge>() != null) return true;

        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}