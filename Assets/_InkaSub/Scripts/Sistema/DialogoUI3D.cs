using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Cuadro de diálogo en pantalla (abajo), con el nombre del animal y el texto escribiéndose
// letra por letra. También muestra el aviso "E: hablar". Lo usa NPCDialogo3D.
public class DialogoUI3D : MonoBehaviour
{
    public static DialogoUI3D instancia;
    // ¿Hay un diálogo en pantalla? (la presentación de un poder nuevo espera a que termine)
    public static bool Abierto => instancia != null && instancia.panel != null && instancia.panel.activeSelf;

    public GameObject panel;
    public Text textoNombre;
    public Text textoDialogo;
    public Text textoContinuar;
    public GameObject prompt;
    [Tooltip("Letras por segundo")]
    public float velocidadEscritura = 45f;

    [Header("Retrato del animal que habla (abajo a la izquierda, como en el 2D)")]
    public Image retrato;
    [Tooltip("El marco del retrato (se esconde si el que habla no tiene retrato)")]
    public GameObject marcoRetrato;
    public float velocidadBoca = 8f;

    private Coroutine escribiendo;
    private string textoCompleto;
    private Sprite[] caras;              // 0 boca cerrada, 1 abierta, 2 parpadeo, 3 abierta
    private float proximoParpadeo, finParpadeo;

    void Awake()
    {
        instancia = this;
        if (panel != null) panel.SetActive(false);
        if (prompt != null) prompt.SetActive(false);
    }

    void Update()
    {
        if (retrato == null || caras == null || caras.Length == 0 || !panel.activeSelf) return;
        float t = Time.unscaledTime;
        if (escribiendo != null && caras.Length >= 2)
        {
            // Habla: la boca se abre y se cierra mientras aparecen las letras
            int paso = Mathf.FloorToInt(t * velocidadBoca) % 4;
            retrato.sprite = caras[paso == 1 ? 1 : (paso == 3 && caras.Length >= 4 ? 3 : 0)];
            return;
        }
        // Callado: parpadea de vez en cuando
        if (t >= proximoParpadeo) { finParpadeo = t + 0.15f; proximoParpadeo = t + Random.Range(2f, 4.5f); }
        retrato.sprite = caras[t < finParpadeo && caras.Length >= 3 ? 2 : 0];
    }

    public void Mostrar(string nombre, Color colorNombre, string texto, string continuar, Sprite[] carasRetrato = null)
    {
        caras = carasRetrato;
        bool hay = caras != null && caras.Length > 0 && caras[0] != null;
        if (marcoRetrato != null) marcoRetrato.SetActive(hay);
        if (hay) retrato.sprite = caras[0];
        panel.SetActive(true);
        textoNombre.text = nombre;
        textoNombre.color = colorNombre;
        textoContinuar.text = continuar;
        textoCompleto = texto;
        if (escribiendo != null) StopCoroutine(escribiendo);
        escribiendo = StartCoroutine(Escribir(texto));
    }

    public void Ocultar()
    {
        if (escribiendo != null) StopCoroutine(escribiendo);
        escribiendo = null;
        panel.SetActive(false);
    }

    // texto = null -> "[E] Hablar" (lo que tenía al empezar)
    public void MostrarPrompt(bool visible, string texto = null)
    {
        if (prompt == null) return;
        Text t = prompt.GetComponent<Text>();
        if (t != null)
        {
            if (textoPromptOriginal == null) textoPromptOriginal = t.text;
            t.text = texto ?? textoPromptOriginal;
        }
        prompt.SetActive(visible);
    }

    private string textoPromptOriginal;

    // Si la frase se está escribiendo, la completa de golpe y devuelve true
    public bool CompletarSiEscribiendo()
    {
        if (escribiendo == null) return false;
        StopCoroutine(escribiendo);
        escribiendo = null;
        textoDialogo.text = textoCompleto;
        return true;
    }

    IEnumerator Escribir(string texto)
    {
        textoDialogo.text = "";
        for (int i = 0; i < texto.Length; i++)
        {
            textoDialogo.text = texto.Substring(0, i + 1);
            if (i % 3 == 0) AudioManager.Sonar(Sonido.TextoDialogo);
            yield return new WaitForSeconds(1f / velocidadEscritura);
        }
        escribiendo = null;
    }
}
