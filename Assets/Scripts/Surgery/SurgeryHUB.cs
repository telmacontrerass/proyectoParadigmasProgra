using UnityEngine;
using UnityEngine.InputSystem;

public class SurgeryHUD : MonoBehaviour
{
    private static readonly Color Panel = new Color(0.05f, 0.1f, 0.14f, 0.82f);
    private static readonly Color Accent = new Color(0.35f, 0.9f, 0.8f);
    private static readonly Color Warning = new Color(1f, 0.45f, 0.4f);

    private SurgeryManager manager;
    private bool showHelp;
    private GUIStyle title, text, small;

    private void Awake()
    {
        manager = GetComponent<SurgeryManager>();
    }

    private void Update()
    {
        var k = Keyboard.current;
        if (k != null && k.hKey.wasPressedThisFrame) showHelp = !showHelp;
    }

    private void OnGUI()
    {
        CreateStyles();

        float scale = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float width = Screen.width / scale;

        Card(new Rect(16, 12, 130, 40));
        Label(new Rect(16, 12, 130, 40), $"LEVEL {LevelController.Current}/{LevelController.Levels}", text, Accent);

        Card(new Rect(width / 2 - 95, 12, 190, 40));
        Label(new Rect(width / 2 - 95, 12, 190, 40), $"ORGANS  {manager.Extracted}/{manager.Total}", text, Color.white);

        int seconds = Mathf.CeilToInt(manager.TimeLeft);
        Card(new Rect(width - 246, 12, 230, 40));
        Label(new Rect(width - 246, 12, 110, 40), $"{seconds / 60}:{seconds % 60:00}", text,
            seconds <= 20 ? Warning : Color.white);
        for (int i = 0; i < manager.Lives; i++)
            Dot(new Rect(width - 130 + i * 21, 25, 14, 14), Warning);

        if (showHelp)
        {
            Card(new Rect(width / 2 - 330, 644, 660, 62));
            Label(new Rect(width / 2 - 330, 648, 660, 28), "Grab arm:  WASD move  ·  Q/E turn  ·  F tweezers", small, Color.white);
            Label(new Rect(width / 2 - 330, 674, 660, 28), "Cut arm:  arrows move  ·  N/M turn  ·  Enter scissors  ·  R restart", small, Color.white);
        }
        else
        {
            Card(new Rect(16, 672, 92, 34));
            Label(new Rect(16, 672, 92, 34), "H  Help", small, Color.white);
        }

        if (manager.Finished) EndPanel(width);
    }

    private void EndPanel(float width)
    {
        Card(new Rect(width / 2 - 240, 270, 480, 180));

        bool won = manager.Won;
        string heading = won ? "Successful surgery!" : "The surgery has failed";
        Label(new Rect(width / 2 - 240, 292, 480, 50), heading, title, won ? Accent : Warning);

        string next = LevelController.Current < LevelController.Levels ? "Space: next level" : "Space: play again";
        string options = won ? next + "    ·    R: repeat" : "R: try again";
        Label(new Rect(width / 2 - 240, 370, 480, 40), options, text, Color.white);
    }

    private void CreateStyles()
    {
        if (title != null) return;

        small = new GUIStyle(GUI.skin.label) { fontSize = 17, alignment = TextAnchor.MiddleCenter };
        text = new GUIStyle(small) { fontSize = 21, fontStyle = FontStyle.Bold };
        title = new GUIStyle(text) { fontSize = 34 };
    }

    private static void Card(Rect rect)
    {
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Panel, 0f, 14f);
    }

    private static void Dot(Rect rect, Color color)
    {
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, rect.width / 2f);
    }

    private static void Label(Rect rect, string content, GUIStyle style, Color color)
    {
        style.normal.textColor = color;
        style.hover.textColor = color;
        GUI.Label(rect, content, style);
    }
}