using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SurgeryFeedback : MonoBehaviour
{
    [SerializeField] private SurgeryManager manager;
    [SerializeField] private float flashDuration = 0.4f;

    private AudioSource audioSource;
    private AudioClip buzz;
    private float flash;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        buzz = CreateTone(150f, 0.3f);
    }

    private void OnEnable()
    {
        manager.MistakeMade += OnMistake;
        manager.GameEnded += OnGameEnded;
    }

    private void OnDisable()
    {
        manager.MistakeMade -= OnMistake;
        manager.GameEnded -= OnGameEnded;
    }

    private void OnMistake()
    {
        flash = flashDuration;
        audioSource.PlayOneShot(buzz);
    }

    private void OnGameEnded(bool victory)
    {
        audioSource.PlayOneShot(CreateTone(victory ? 880f : 100f, 0.8f));
    }

    private void Update()
    {
        flash = Mathf.Max(0f, flash - Time.deltaTime);
    }

    private void OnGUI()
    {
        if (flash <= 0f) return;

        GUI.color = new Color(1f, 0f, 0f, 0.4f * flash / flashDuration);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private static AudioClip CreateTone(float frequency, float duration)
    {
        const int sampleRate = 44100;
        float[] samples = new float[(int)(sampleRate * duration)];

        for (int i = 0; i < samples.Length; i++)
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * 0.3f;

        AudioClip clip = AudioClip.Create("tone", samples.Length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}