using UnityEngine;

// Patrón Observer: este script (subscriber) escucha a la pinza
public class AgarrePieza : MonoBehaviour
{
    [SerializeField] private PinzaBasica pinza;
    [SerializeField] private Rigidbody pieza;
    [SerializeField] private MinijuegoTraslado minijuego;

    private Collider colPieza;
    private bool sujeta;

    private void Awake()
    {
        colPieza = pieza.GetComponent<Collider>();
    }

    // Suscribirse
    private void OnEnable()
    {
        pinza.EstadoCambiado += AlCambiarEstado;
    }

    // Darse de baja
    private void OnDisable()
    {
        pinza.EstadoCambiado -= AlCambiarEstado;
    }

    private void AlCambiarEstado(EstadoPinza estado)
    {
        if (estado == EstadoPinza.Cerrada && pinza.Sujeta(colPieza))
        {
            Coger();
        }
        else if (estado == EstadoPinza.Abriendo && sujeta)
        {
            Soltar();
        }
    }

    private void Coger()
    {
        sujeta = true;
        pieza.isKinematic = true;                     // la física deja de moverla
        pieza.transform.SetParent(pinza.transform);   // se mueve con la pinza
        minijuego.MarcarPiezaSujeta(true);
    }

    private void Soltar()
    {
        sujeta = false;
        pieza.transform.SetParent(null);              // deja de seguir a la pinza
        pieza.isKinematic = false;                    // vuelve a tener física y cae
        minijuego.MarcarPiezaSujeta(false);
    }
}