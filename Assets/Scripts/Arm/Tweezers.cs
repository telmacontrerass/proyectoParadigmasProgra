using System;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public enum EstadoPinza
{
    Abierta,
    Cerrando,
    Cerrada,
    Abriendo
}

// Patrón Observer: la pinza (publisher) avisa cuando cambia de estado
public class PinzaBasica : MonoBehaviour
{
    [Header("Dedos (cada uno necesita un BoxCollider)")]
    [SerializeField] private Transform dedoIzquierdo;
    [SerializeField] private Transform dedoDerecho;

    [Header("Ajustes")]
    [SerializeField] private float distanciaAbierta = 0.30f;  // posición inicial de cada dedo
    [SerializeField] private float distanciaMinima = 0f;      // tope si no choca con nada
    [SerializeField] private float velocidad = 0.3f;          // unidades por segundo
    [SerializeField] private LayerMask capasObstaculo = ~0;   // con qué capas puede chocar

    private EstadoPinza estado = EstadoPinza.Abierta;

    private float distIzq;
    private float distDer;
    private BoxCollider colIzq;
    private BoxCollider colDer;
    private readonly Collider[] buffer = new Collider[8];

    public EstadoPinza Estado => estado;

    // ---------- Observer ----------

    public event Action<EstadoPinza> EstadoCambiado;

    private void CambiarEstado(EstadoPinza nuevo)
    {
        estado = nuevo;
        EstadoCambiado?.Invoke(nuevo);   // avisa a los suscriptores
    }

    // true si los dos dedos están tocando el objeto
    public bool Sujeta(Collider objeto)
    {
        return Toca(colIzq, objeto) && Toca(colDer, objeto);
    }

    private bool Toca(BoxCollider dedo, Collider objeto)
    {
        Bounds zona = dedo.bounds;
        zona.Expand(0.04f);              // un poco de margen
        return zona.Intersects(objeto.bounds);
    }

    // ---------- Unity ----------

    private void Awake()
    {
        colIzq = dedoIzquierdo.GetComponent<BoxCollider>();
        colDer = dedoDerecho.GetComponent<BoxCollider>();

        distIzq = distanciaAbierta;
        distDer = distanciaAbierta;
        AplicarPosiciones();
    }

    private void Update()
    {
        if (TeclaPulsada())
        {
            AlternarEstado();
        }

        switch (estado)
        {
            case EstadoPinza.Cerrando:
                ActualizarCerrando();
                break;
            case EstadoPinza.Abriendo:
                ActualizarAbriendo();
                break;
                // Abierta y Cerrada: no hacen nada, esperan a la tecla
        }
    }

    // ---------- Input ----------

    private bool TeclaPulsada()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    // ---------- Transiciones ----------

    private void AlternarEstado()
    {
        switch (estado)
        {
            case EstadoPinza.Abierta:
            case EstadoPinza.Abriendo:
                CambiarEstado(EstadoPinza.Cerrando);
                break;

            case EstadoPinza.Cerrada:
            case EstadoPinza.Cerrando:
                CambiarEstado(EstadoPinza.Abriendo);
                break;
        }
    }

    // ---------- Estados ----------

    private void ActualizarCerrando()
    {
        float paso = velocidad * Time.deltaTime;

        bool izqSeMueve = MoverDedo(dedoIzquierdo, colIzq, ref distIzq, -1f, paso);
        bool derSeMueve = MoverDedo(dedoDerecho, colDer, ref distDer, 1f, paso);

        // Si ningún dedo puede avanzar más, la pinza ha terminado de cerrar
        if (!izqSeMueve && !derSeMueve)
        {
            CambiarEstado(EstadoPinza.Cerrada);
        }
    }

    private void ActualizarAbriendo()
    {
        float paso = velocidad * Time.deltaTime;

        distIzq = Mathf.Min(distIzq + paso, distanciaAbierta);
        distDer = Mathf.Min(distDer + paso, distanciaAbierta);
        AplicarPosiciones();

        if (distIzq >= distanciaAbierta && distDer >= distanciaAbierta)
        {
            CambiarEstado(EstadoPinza.Abierta);
        }
    }

    // ---------- Movimiento y colisiones ----------

    // Devuelve true si el dedo ha podido moverse, false si está bloqueado o en su tope
    private bool MoverDedo(Transform dedo, BoxCollider col, ref float distancia, float signo, float paso)
    {
        float nuevaDistancia = Mathf.Max(distancia - paso, distanciaMinima);
        if (Mathf.Approximately(nuevaDistancia, distancia)) return false;

        Vector3 nuevaPosLocal = new Vector3(signo * nuevaDistancia, 0f, 0f);
        if (HayObstaculo(dedo, col, nuevaPosLocal)) return false;

        distancia = nuevaDistancia;
        dedo.localPosition = nuevaPosLocal;
        return true;
    }

    // Comprueba si el dedo, colocado en la nueva posición, tocaría algo
    private bool HayObstaculo(Transform dedo, BoxCollider col, Vector3 nuevaPosLocal)
    {
        Vector3 nuevaPosMundo = dedo.parent != null
            ? dedo.parent.TransformPoint(nuevaPosLocal)
            : nuevaPosLocal;

        Vector3 centro = col.bounds.center + (nuevaPosMundo - dedo.position);

        Vector3 escala = dedo.lossyScale;
        Vector3 mitad = new Vector3(
            Mathf.Abs(col.size.x * escala.x),
            Mathf.Abs(col.size.y * escala.y),
            Mathf.Abs(col.size.z * escala.z)) * 0.5f;

        int n = Physics.OverlapBoxNonAlloc(centro, mitad, buffer, dedo.rotation,
                                           capasObstaculo, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < n; i++)
        {
            // Ignora su propio collider (y los de sus hijos)
            if (buffer[i] == col || buffer[i].transform.IsChildOf(dedo)) continue;
            return true;
        }
        return false;
    }

    private void AplicarPosiciones()
    {
        dedoIzquierdo.localPosition = new Vector3(-distIzq, 0f, 0f);
        dedoDerecho.localPosition = new Vector3(distDer, 0f, 0f);
    }
}