using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    public const int Levels = 3;
    public static int Current = 1;   

    private SurgeryManager manager;
    private bool won;

    public void Init(SurgeryManager surgery)
    {
        manager = surgery;
        manager.GameEnded += OnGameEnded;
    }

    private void OnDestroy()
    {
        if (manager != null) manager.GameEnded -= OnGameEnded;
    }

    private void OnGameEnded(bool victory) => won = victory;

    private void Update()
    {
        var k = Keyboard.current;
        if (!won || k == null || !k.spaceKey.wasPressedThisFrame) return;

        Current = Current < Levels ? Current + 1 : 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}