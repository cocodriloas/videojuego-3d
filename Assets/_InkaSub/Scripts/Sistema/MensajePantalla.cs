using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Muestra un mensaje grande en el centro de la pantalla por unos segundos.
// Uso desde cualquier script: MensajePantalla.Mostrar("¡Hola!");
[RequireComponent(typeof(Text))]
public class MensajePantalla : MonoBehaviour
{
    static MensajePantalla instancia;

    public float duracion = 2.5f;

    private Text texto;
    private Coroutine rutina;

    void Awake()
    {
        instancia = this;
        texto = GetComponent<Text>();
        texto.enabled = false;
    }

    public static void Mostrar(string mensaje)
    {
        if (instancia == null) { Debug.Log(mensaje); return; }
        if (instancia.rutina != null) instancia.StopCoroutine(instancia.rutina);
        instancia.rutina = instancia.StartCoroutine(instancia.Rutina(mensaje));
    }

    IEnumerator Rutina(string mensaje)
    {
        texto.text = mensaje;
        texto.enabled = true;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            // Entra creciendo un poco y se desvanece al final
            float escala = Mathf.Lerp(1.3f, 1f, Mathf.Clamp01(t / 0.2f));
            transform.localScale = Vector3.one * escala;
            Color c = texto.color;
            c.a = t > duracion - 0.5f ? (duracion - t) / 0.5f : 1f;
            texto.color = c;
            yield return null;
        }
        texto.enabled = false;
    }
}
