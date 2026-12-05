using UnityEngine;

// Cangrejo peludo (Cancer setosus) que guarda el progreso: si el submarino pierde,
// reaparece aquí. Necesita un Collider con "Is Trigger".
public class PuntoControl3D : MonoBehaviour
{
    public static PuntoControl3D Ultimo { get; private set; }

    [Tooltip("Dónde reaparece el submarino, relativo al cangrejo")]
    public Vector3 desplazamientoReaparicion = new Vector3(0f, 2f, 0f);
    [Tooltip("Al activarse también repara el casco por completo")]
    public bool curarAlActivar = true;
    [Tooltip("Se muestra al activarse (por ejemplo, un brillo o una burbuja). Opcional.")]
    public GameObject efectoActivado;

    private bool activado = false;

    public Vector3 PosicionReaparicion => transform.position + desplazamientoReaparicion;

    void Start()
    {
        if (efectoActivado != null) efectoActivado.SetActive(false);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (activado || !otro.CompareTag("Player")) return;
        activado = true;
        Ultimo = this;

        if (curarAlActivar && SubmarinoSalud3D.instancia != null) SubmarinoSalud3D.instancia.CurarCompleto();
        if (efectoActivado != null) efectoActivado.SetActive(true);
        CangrejoAnimado cangrejo = GetComponent<CangrejoAnimado>();
        if (cangrejo != null) cangrejo.Activar();
        ProgresoJuego3D.Guardar(this);   // la partida queda guardada en disco
        MensajePantalla.Mostrar("¡PUNTO DE CONTROL!  Partida guardada");
        AudioManager.Sonar(Sonido.Estacion);
        Debug.Log("Punto de control activado: " + name);
    }

    // Al cargar una partida: este cangrejo ya estaba activado (sin mensaje ni sonido)
    public void Restaurar()
    {
        activado = true;
        Ultimo = this;
        if (efectoActivado != null) efectoActivado.SetActive(true);
        CangrejoAnimado cangrejo = GetComponent<CangrejoAnimado>();
        if (cangrejo != null) cangrejo.Activar();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(PosicionReaparicion, 0.5f);
    }
}
