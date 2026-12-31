using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPiece : MonoBehaviour
{
    const float Half = 0.3f, Speed = 3f;
    Maze maze;
    bool touching; 
    bool done;     
    public bool Frozen; 

    public void Init(Maze m)
    {
        maze = m;
        done = false;
        touching = false;
        transform.position = Maze.ToWorld(m.Start);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (Frozen || done || maze == null || k == null) return;

        float x = 0, z = 0;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1;

        float step = Speed * Mathf.Min(Time.deltaTime, 0.05f);
        bool hitX = TryMove(new Vector3(x * step, 0, 0));
        bool hitZ = TryMove(new Vector3(0, 0, z * step));
        if (x != 0 || z != 0) touching = hitX || hitZ;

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