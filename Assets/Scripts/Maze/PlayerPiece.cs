using UnityEngine;


public class PlayerPiece : MonoBehaviour
{
    const float Half = 0.18f;
    Maze maze;
    bool touching, done, holding, wasClosed;
    public bool Frozen;
    public ArmController arm;

    public void Init(Maze m)
    {
        maze = m;
        done = touching = holding = wasClosed = false;
        transform.position = Maze.ToWorld(m.Start);
    }

    void Update()
    {
        if (Frozen || done || maze == null || arm == null) return;

        Vector3 d = arm.TipPosition - transform.position;
        d.y = 0;
        
        if (!arm.IsClosed) holding = false;
        else if (!wasClosed && d.magnitude < 0.5f) holding = true;
        wasClosed = arm.IsClosed;

        if (d.magnitude > 1f) holding = false; 
        if (!holding || d.magnitude < 0.01f) return;

        Vector3 step = Vector3.ClampMagnitude(d, 4f * Mathf.Min(Time.deltaTime, 0.05f));
        bool hitX = TryMove(new Vector3(step.x, 0, 0));
        bool hitZ = TryMove(new Vector3(0, 0, step.z));
        touching = hitX || hitZ;

        if (Maze.ToCell(transform.position) == maze.Goal)
        {
            done = true;
            GameEvents.RaiseLevelCompleted();
        }
    }

    bool TryMove(Vector3 delta)
    {
        if (delta == Vector3.zero) return false;
        Vector3 next = transform.position + delta;
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                var cell = Maze.ToCell(next + new Vector3(sx * Half, 0, sz * Half));
                if (!maze.IsWall(cell)) continue;
                if (!touching) { touching = true; GameEvents.RaiseWallHit(cell); }
                return true;
            }
        transform.position = next;
        return false;
    }
}