using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Estación de reparación de un solo uso (igual que en el juego 2D): al acercarte aparece
// "[E] Reparar"; con E el casco queda completo. Mientras está disponible, su cruz verde
// parpadea; después de usarla queda apagada. Necesita un Collider con "Is Trigger".
public class EstacionReparacion3D : MonoBehaviour
{
    [Tooltip("La luz que parpadea mientras está disponible (si está vacía se crea una)")]
    public Light luz;
    [Tooltip("Las piezas que brillan (la cruz). Se apagan al usarla")]
    public Renderer[] piezasBrillantes;
    public float velocidadParpadeo = 2f;

    private bool jugadorCerca, usada;
    private SubmarinoSalud3D salud;

    void Start()
    {
        if (luz == null)
        {
            GameObject l = new GameObject("Luz estación");
            l.transform.SetParent(transform, false);
            l.transform.localPosition = Vector3.up * 2f;
            luz = l.AddComponent<Light>();
            luz.type = LightType.Point;
            luz.color = new Color(0.3f, 1f, 0.5f);
            luz.range = 8f;
        }
    }

    void Update()
    {
        if (!usada) luz.intensity = 2f + Mathf.Sin(Time.time * velocidadParpadeo * Mathf.PI) * 1.5f;

        Keyboard teclado = Keyboard.current;
        if (jugadorCerca && !usada && Time.timeScale > 0f && teclado != null && teclado.eKey.wasPressedThisFrame)
            Usar();
    }

    public void Usar()
    {
        // Si el submarino está hundido (esperando reaparecer), la estación no se gasta
        if (usada || (salud != null && salud.EstaDerrotado)) return;
        usada = true;
        if (salud != null) salud.CurarCompleto();
        AudioManager.Sonar(Sonido.Estacion);
        MensajePantalla.Mostrar("¡CASCO REPARADO!");
        if (DialogoUI3D.instancia != null) DialogoUI3D.instancia.MostrarPrompt(false);
        StartCoroutine(Apagar());
    }

    public bool Usada => usada;

    IEnumerator Apagar()
    {
        // Destello fuerte y luego se apaga para siempre
        for (float t = 0f; t < 0.6f; t += Time.deltaTime)
        {
            luz.intensity = Mathf.Lerp(10f, 0f, t / 0.6f);
            yield return null;
        }
        luz.enabled = false;
        if (piezasBrillantes != null)
            foreach (Renderer r in piezasBrillantes)
                if (r != null) r.material.DisableKeyword("_EMISSION");
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        jugadorCerca = true;
        salud = otro.GetComponent<SubmarinoSalud3D>();
        if (!usada && DialogoUI3D.instancia != null) DialogoUI3D.instancia.MostrarPrompt(true, "[E]  Reparar el casco");
    }

    void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        jugadorCerca = false;
        if (DialogoUI3D.instancia != null) DialogoUI3D.instancia.MostrarPrompt(false);
    }
}
