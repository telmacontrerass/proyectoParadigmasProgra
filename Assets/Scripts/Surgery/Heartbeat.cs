using UnityEngine;


public class Heartbeat : MonoBehaviour
{
    private Vector3 start;
    private float amplitude;

    public void Init(float size)
    {
        amplitude = size;
        start = transform.position;
    }

    private void Update()
    {
        if (amplitude <= 0f) return;
        transform.position = start + Vector3.right * Mathf.Sin(Time.time * 4f) * amplitude;
    }
}