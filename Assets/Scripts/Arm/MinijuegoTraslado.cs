using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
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

    [Header("Brazo")]
    [SerializeField] private ArmController prefabBrazo;
    [SerializeField] private float radioAgarre = 0.4f;   
    [SerializeField] private float alturaAgarre = 0.3f;

    [Header("Escena")]
    [SerializeField] private BoxCollider pieza;
    [SerializeField] private BoxCollider mesa;
    [SerializeField] private Renderer zonaDestino;

    [SerializeField] private bool piezaSujeta;

    private Estado estado = Estado.Preparado;
    private ArmController brazo;
    private PinzaBasica pinza;
    private Transform dedoIzquierdo;
    private Transform dedoDerecho;
    private float aperturaMaxima;
    private float apertura;

    private bool Cerrando =>
        pinza.Estado == EstadoPinza.Cerrando || pinza.Estado == EstadoPinza.Cerrada;
    private float tiempoBienColocada;
    private float tiempoJuego;
    private float velocidadCaida;
    private bool estabaLista;
    private bool cayendo;
    private Vector3 desfase;
    private float anguloAnterior;
    private Color colorZona;

    private const float TiempoParaConfirmar = 0.5f;
    private const float ToleranciaAltura = 0.015f;

    public void MarcarPiezaSujeta(bool sujeta)
    {
        piezaSujeta = sujeta;
    }

    private void Start()
    {
        colorZona = zonaDestino.material.color;

        Rigidbody rb = pieza.attachedRigidbody;
        if (rb != null) rb.isKinematic = true;

        brazo = Instantiate(prefabBrazo);
        pinza = brazo.GetComponentInChildren<PinzaBasica>();
        dedoIzquierdo = (Transform)Leer("dedoIzquierdo");
        dedoDerecho = (Transform)Leer("dedoDerecho");
        aperturaMaxima = (float)Leer("distanciaAbierta");
        apertura = aperturaMaxima;
        brazo.PlaceTip(new Vector3(pieza.bounds.center.x + 1.5f, 1.4f, pieza.bounds.center.z));
    }

    private object Leer(string campo)
    {
        return typeof(PinzaBasica)
            .GetField(campo, BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(pinza);
    }

    private void MoverDedos()
    {
        float objetivo = aperturaMaxima;

        if (Cerrando)
        {
            objetivo = 0.05f;

            if (piezaSujeta)
            {
                Vector3 eje = pinza.transform.right;
                Vector3 mitad = pieza.bounds.extents;
                float ancho = Mathf.Abs(eje.x) * mitad.x + Mathf.Abs(eje.z) * mitad.z;
                float grosor = Mathf.Abs(dedoIzquierdo.lossyScale.x) * 0.5f;
                objetivo = Mathf.Min(aperturaMaxima, (ancho + grosor) / Mathf.Abs(pinza.transform.lossyScale.x));
            }
        }

        apertura = Mathf.MoveTowards(apertura, objetivo, 0.6f * Time.deltaTime);
        dedoIzquierdo.localPosition = new Vector3(-apertura, 0f, 0f);
        dedoDerecho.localPosition = new Vector3(apertura, 0f, 0f);
    }

    private void Update()
    {
        var k = Keyboard.current;
        if (estado != Estado.Jugando || k == null || !k.fKey.wasPressedThisFrame) return;

        bool abierta = pinza.Estado == EstadoPinza.Abierta || pinza.Estado == EstadoPinza.Abriendo;

        if (abierta) pinza.Cerrar();
        else pinza.Abrir();
    }

    private void LateUpdate()
    {
        MoverDedos();

        if (cayendo)
        {
            velocidadCaida += 9.8f * Time.deltaTime;
            pieza.transform.position += Vector3.down * velocidadCaida * Time.deltaTime;
        }

        if (estado != Estado.Jugando) return;

        tiempoJuego += Time.deltaTime;

        bool lista = Cerrando && brazo.TipPosition.y <= alturaAgarre;

        if (lista && !estabaLista && !piezaSujeta) IntentarCoger();
        estabaLista = lista;

        if (!piezaSujeta) return;

        if (Cerrando) ArrastrarPieza();
        else Soltar();
    }

    private void IntentarCoger()
    {
        Vector3 diferencia = pieza.bounds.ClosestPoint(brazo.TipPosition) - brazo.TipPosition;
        diferencia.y = 0f;
        if (diferencia.magnitude > radioAgarre) return;

        desfase = pieza.transform.position - brazo.TipPosition;
        anguloAnterior = brazo.transform.eulerAngles.y;
        MarcarPiezaSujeta(true);
    }

    private void ArrastrarPieza()
    {
        float giro = Mathf.DeltaAngle(anguloAnterior, brazo.transform.eulerAngles.y);
        anguloAnterior = brazo.transform.eulerAngles.y;
        desfase = Quaternion.Euler(0f, giro, 0f) * desfase;
        pieza.transform.Rotate(0f, giro, 0f, Space.World);

        Vector3 destino = brazo.TipPosition + desfase;
        destino.y = pieza.transform.position.y;
        pieza.transform.position = destino;
    }

    private void Soltar()
    {
        MarcarPiezaSujeta(false);

        Vector3 centro = pieza.transform.position;
        Bounds tablero = mesa.bounds;

        cayendo = centro.x < tablero.min.x || centro.x > tablero.max.x ||
                  centro.z < tablero.min.z || centro.z > tablero.max.z;
    }

    private void FixedUpdate()
    {
        if (estado != Estado.Jugando) return;

        Bounds cubo = pieza.bounds;
        Bounds tablero = mesa.bounds;
        Bounds destino = zonaDestino.bounds;

        if (cubo.max.y < tablero.min.y)
        {
            Terminar(Estado.Fallido);
            return;
        }

        bool dentroDelDestino =
            cubo.min.x >= destino.min.x &&
            cubo.max.x <= destino.max.x &&
            cubo.min.z >= destino.min.z &&
            cubo.max.z <= destino.max.z;

        bool aLaAlturaDeLaMesa =
            Mathf.Abs(cubo.min.y - tablero.max.y) <= ToleranciaAltura;

        zonaDestino.material.color = dentroDelDestino && piezaSujeta ? Color.yellow : colorZona;

        if (piezaSujeta || !dentroDelDestino || !aLaAlturaDeLaMesa)
        {
            tiempoBienColocada = 0f;
            return;
        }

        tiempoBienColocada += Time.fixedDeltaTime;

        if (tiempoBienColocada >= TiempoParaConfirmar)
        {
            Terminar(Estado.Completado);
        }
    }

    private void Terminar(Estado resultado)
    {
        estado = resultado;
        brazo.Source = null;
    }

    private void OnGUI()
    {
        float ancho = Mathf.Min(460f, Screen.width - 24f);
        GUILayout.BeginArea(new Rect(12f, 12f, ancho, 130f), GUI.skin.box);

        switch (estado)
        {
            case Estado.Preparado:
                GUILayout.Label("Entrenamiento 1 · Precisión");
                GUILayout.Label("WASD: mover · Q/E: girar · Espacio o F: coger y soltar");

                if (GUILayout.Button("Empezar"))
                {
                    estado = Estado.Jugando;
                    brazo.Source = new KeyboardArmSource();
                }
                break;

            case Estado.Jugando:
                GUILayout.Label("Lleva la pieza a la zona marcada y suéltala.");
                GUILayout.Label($"Tiempo: {tiempoJuego:F1} s");
                break;

            case Estado.Completado:
                GUILayout.Label($"¡Ejercicio completado en {tiempoJuego:F1} s!");
                MostrarBotonReintentar();
                break;

            case Estado.Fallido:
                GUILayout.Label("La pieza ha caído de la mesa.");
                MostrarBotonReintentar();
                break;
        }

        GUILayout.EndArea();

        
        Vector3 d = pieza.bounds.ClosestPoint(brazo.TipPosition) - brazo.TipPosition;
        d.y = 0f;
        GUI.Label(new Rect(12f, Screen.height - 30f, 700f, 25f),
            $"Pinza: {pinza.Estado} | altura {brazo.TipPosition.y:F2} | distancia {d.magnitude:F2} | sujeta: {piezaSujeta}");
    }

    private void MostrarBotonReintentar()
    {
        if (GUILayout.Button("Reintentar"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}