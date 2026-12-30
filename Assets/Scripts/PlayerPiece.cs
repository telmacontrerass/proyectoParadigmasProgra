using UnityEngine;
using UnityEngine.InputSystem;

// Pieza que mueve el jugador con WASD o las flechas
public class PlayerPiece : MonoBehaviour
{
    const float Half = 0.3f, Speed = 3f;
    Maze maze;

    public void Init(Maze m)
    {
        maze = m;
        transform.position = Maze.ToWorld(m.Start);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (maze == null || k == null) return;

        float x = 0, z = 0;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1;

        float step = Speed * Mathf.Min(Time.deltaTime, 0.05f);
        TryMove(new Vector3(x * step, 0, 0));
        TryMove(new Vector3(0, 0, z * step));
    }

    // Solo se mueve si ninguna esquina entra en una pared
    void TryMove(Vector3 delta)
    {
        Vector3 next = transform.position + delta;
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                if (maze.IsWall(Maze.ToCell(next + new Vector3(sx * Half, 0, sz * Half))))
                    return;
        transform.position = next;
    }
}