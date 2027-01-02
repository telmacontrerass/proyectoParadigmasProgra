using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SurgeryManager : MonoBehaviour
{
    [SerializeField] private DualArmController arms;
    [SerializeField] private Organ[] organs;
    [SerializeField] private int lives = 3;
    [SerializeField] private float timeLeft = 120f;
    [SerializeField] private float mistakeCooldown = 1f;

    public event Action MistakeMade;
    public event Action<bool> GameEnded;

    private int extracted;
    private float lastMistake = -10f;
    private bool finished;
    private bool won;

    private void OnEnable()
    {
        foreach (Organ o in organs) o.Extracted += CountOrgan;
    }

    private void OnDisable()
    {
        foreach (Organ o in organs) o.Extracted -= CountOrgan;
    }

    private void Update()
    {
        var k = Keyboard.current;
        if (k != null && k.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (finished) return;

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        if (timeLeft <= 0f) EndGame(false);
    }

    public void RegisterMistake()
    {
        if (finished || Time.time - lastMistake < mistakeCooldown) return;

        lastMistake = Time.time;
        lives--;
        MistakeMade?.Invoke();

        if (lives <= 0) EndGame(false);
    }

    private void CountOrgan(Organ organ)
    {
        if (finished) return;

        extracted++;
        if (extracted >= organs.Length) EndGame(true);
    }

    private void EndGame(bool victory)
    {
        finished = true;
        won = victory;
        arms.Lock();
        GameEnded?.Invoke(victory);
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 22;

        GUI.Label(new Rect(20, 20, 600, 35), $"Lives: {lives}    Time: {Mathf.CeilToInt(timeLeft)} s");
        GUI.Label(new Rect(20, 55, 600, 35), $"Organs: {extracted}/{organs.Length}");
        GUI.Label(new Rect(20, 90, 900, 35), "Grab: WASD, Q/E, F | Cut: arrows, N/M, Enter | R: restart");

        if (!finished) return;

        string message = won ? "Successful surgery!" : "The surgery has failed";
        GUI.Box(new Rect(Screen.width / 2 - 200, Screen.height / 2 - 60, 400, 120), "");
        GUI.Label(new Rect(Screen.width / 2 - 130, Screen.height / 2 - 35, 300, 35), message);
        GUI.Label(new Rect(Screen.width / 2 - 130, Screen.height / 2 + 5, 300, 35), "Press R to retry");
    }
}