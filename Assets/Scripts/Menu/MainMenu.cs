using System;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Serializable]
    private class Minigame
    {
        public string title;
        public string sceneName;
    }

    [SerializeField]
    private Minigame[] minigames =
    {
        new Minigame { title = "1. Precision", sceneName = "Minijuego01_Traslado" },
        new Minigame { title = "2. Maze", sceneName = "Maze" },
        new Minigame { title = "3. Surgery", sceneName = "Surgery" }
    };

    private void OnGUI()
    {
        // Se adapta al tamaño de la pantalla
        float scale = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float x = Screen.width / scale / 2f - 160f;

        var titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 40, alignment = TextAnchor.MiddleCenter };
        var buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 22 };

        GUI.Label(new Rect(x - 100f, 120f, 520f, 60f), "Da Vinci Simulator", titleStyle);

        float y = 240f;
        foreach (Minigame minigame in minigames)
        {
            if (GUI.Button(new Rect(x, y, 320f, 55f), minigame.title, buttonStyle))
                SceneNavigator.Instance.Open(minigame.sceneName);
            y += 70f;
        }

        if (GUI.Button(new Rect(x, y, 320f, 55f), "Exit", buttonStyle))
            Application.Quit();
    }
}