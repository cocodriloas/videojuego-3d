using UnityEngine;

// Cambio de sección o final: al llegar se muestra un mensaje.
// Si es el FINAL, además suena la victoria (y se apaga la música).
// Necesita un Collider con "Is Trigger".
public class MetaSeccion : MonoBehaviour
{
    public string mensaje = "¡SECCIÓN COMPLETADA!";
    [Tooltip("Marcado = final del juego (suena la victoria). Desmarcado = solo cambia de sección")]
    public bool esFinal = true;
    private bool alcanzada = false;

    void OnTriggerEnter(Collider otro)
    {
        if (alcanzada || !otro.CompareTag("Player")) return;
        alcanzada = true;
        if (esFinal) AudioManager.TocarJingle(true);
        else AudioManager.Sonar(Sonido.Desbloqueo);
        MensajePantalla.Mostrar(mensaje);
    }
}
