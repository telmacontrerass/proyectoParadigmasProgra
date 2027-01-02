using UnityEngine;

public class OrganTray : MonoBehaviour
{
    [SerializeField] private OrganGrabber grabber;
    [SerializeField] private float radius = 0.8f;

    private void Update()
    {
        Organ organ = grabber.Held;
        if (organ == null || !organ.Cord.IsCut) return;
        if (Cord.FlatDistance(organ.transform.position, transform.position) > radius) return;

        grabber.Forget();
        organ.Extract(transform.position);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}