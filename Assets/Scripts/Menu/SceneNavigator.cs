using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Patrón Singleton: un único navegador que sobrevive al cambiar de escena
public class SceneNavigator : MonoBehaviour
{
    private const string MenuScene = "MainMenu";

    public static SceneNavigator Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);   // ya existe uno, sobra este
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;

        if (SceneManager.GetActiveScene().name != MenuScene) Open(MenuScene);
    }

    public void Open(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}