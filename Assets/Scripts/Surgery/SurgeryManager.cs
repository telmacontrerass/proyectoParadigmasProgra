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

    public int Lives => Mathf.Max(0, lives);
    public float TimeLeft => timeLeft;
    public int Extracted => extracted;
    public int Total => organs.Length;
    public bool Finished => finished;
    public bool Won => won;

    private int extracted;
    private float lastMistake = -10f;
    private bool finished;
    private bool won;

    private void Awake()
    {
        gameObject.AddComponent<SurgeryHUD>();
    }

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

}