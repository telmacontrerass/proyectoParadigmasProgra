//Código para comparar los cuatro bordes del cubo con los del cuadrado verde
//Así, si una esquina sobresale, se puede seguir corrigiendo
//También comprueba la altura de la cara inferior del cubo y espera medio segundo antes
//de dar la victoria

using UnityEngine;
using UnityEngine.SceneManagement;

public class MinijuegoTraslado : MonoBehaviour
{
    private enum Estado
    {
        Preparado,
        Jugando,
        Completado,
        Fallido
    }

    [SerializeField] private BoxCollider pieza;
    [SerializeField] private BoxCollider mesa;
    [SerializeField] private Renderer zonaDestino;

    // Durante las pruebas se puede cambiar desde el Inspector.
    [SerializeField] private bool piezaSujeta;

    private Estado estado = Estado.Preparado;
    private float tiempoBienColocada;

    private const float TiempoParaConfirmar = 0.5f;
    private const float ToleranciaAltura = 0.015f;

    // El controlador del brazo podrá llamar a este método al coger o soltar la pieza.
    public void MarcarPiezaSujeta(bool sujeta)
    {
        piezaSujeta = sujeta;
    }

    private void FixedUpdate()
    {
        if (estado != Estado.Jugando)
        {
            return;
        }

        Bounds cubo = pieza.bounds;
        Bounds tablero = mesa.bounds;
        Bounds destino = zonaDestino.bounds;

        if (cubo.max.y < tablero.min.y)
        {
            estado = Estado.Fallido;
            return;
        }

        bool dentroDelDestino =
            cubo.min.x >= destino.min.x &&
            cubo.max.x <= destino.max.x &&
            cubo.min.z >= destino.min.z &&
            cubo.max.z <= destino.max.z;

        bool aLaAlturaDeLaMesa =
            Mathf.Abs(cubo.min.y - tablero.max.y) <= ToleranciaAltura;

        if (piezaSujeta || !dentroDelDestino || !aLaAlturaDeLaMesa)
        {
            tiempoBienColocada = 0f;
            return;
        }

        tiempoBienColocada += Time.fixedDeltaTime;

        if (tiempoBienColocada >= TiempoParaConfirmar)
        {
            estado = Estado.Completado;
        }
    }

    private void OnGUI()
    {
        float ancho = Mathf.Min(460f, Screen.width - 24f);
        GUILayout.BeginArea(new Rect(12f, 12f, ancho, 140f), GUI.skin.box);

        switch (estado)
        {
            case Estado.Preparado:
                GUILayout.Label("Entrenamiento 1 · Precisión");
                GUILayout.Label("Coge la pieza con la pinza y déjala dentro de la zona marcada.");

                if (GUILayout.Button("Empezar"))
                {
                    estado = Estado.Jugando;
                }
                break;

            case Estado.Jugando:
                GUILayout.Label("Coge la pieza con la pinza y déjala dentro de la zona marcada.");
                break;

            case Estado.Completado:
                GUILayout.Label("¡Ejercicio completado! Has colocado la pieza dentro de la zona.");
                MostrarBotonReintentar();
                break;

            case Estado.Fallido:
                GUILayout.Label("La pieza ha caído de la mesa.");
                MostrarBotonReintentar();
                break;
        }

        GUILayout.EndArea();
    }

    private void MostrarBotonReintentar()
    {
        if (GUILayout.Button("Reintentar"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}