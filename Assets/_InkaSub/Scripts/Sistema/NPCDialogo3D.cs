using UnityEngine;
using UnityEngine.InputSystem;

// Animal con el que se puede hablar (igual que NPCInteraccion del juego 2D):
// al acercarte aparece "E: hablar"; con E se muestran sus frases una por una.
// Al terminar, YaHablo pasa a true (las Barrera3D que lo esperan se abren solas).
// Necesita un Collider con "Is Trigger" (la zona donde se le puede hablar).
public class NPCDialogo3D : MonoBehaviour
{
    public string nombreNPC = "";
    [TextArea(2, 4)] public string[] dialogos;
    [Tooltip("Color del nombre en el cuadro de diálogo")]
    public Color colorNombre = new Color(0.5f, 1f, 0.7f);

    [Header("Indicador encima del animal")]
    [Tooltip("Altura del signo de exclamación sobre el animal")]
    public float alturaIndicador = 2.2f;

    [Header("Retrato para el diálogo (la hoja del 2D: fila de abajo = caras)")]
    [Tooltip("Hoja de 4 x 2: arriba nadando, abajo la cara (cerrada, abierta, parpadeo, abierta)")]
    public Texture2D hojaRetrato;
    private Sprite[] caras;

    public bool YaHablo { get; private set; }

    private bool jugadorCerca, hablando;
    private int indice;
    private Transform indicador;
    private AnimacionNadar nado;

    void Start()
    {
        indicador = CrearIndicador();
        nado = GetComponent<AnimacionNadar>();
        if (hojaRetrato != null)
        {
            // Fila de abajo de la hoja (en la textura, y = 0 es abajo)
            float w = hojaRetrato.width / 4f, h = hojaRetrato.height / 2f;
            caras = new Sprite[4];
            for (int i = 0; i < 4; i++)
                caras[i] = Sprite.Create(hojaRetrato, new Rect(i * w, 0f, w, h), new Vector2(0.5f, 0.5f), 100f);
        }
    }

    void Update()
    {
        // El "!" flota sobre el animal hasta que le hablas
        if (indicador != null)
        {
            indicador.gameObject.SetActive(!YaHablo && !hablando);
            indicador.position = transform.position + Vector3.up * (alturaIndicador + Mathf.Sin(Time.time * 3f) * 0.15f);
            if (Camera.main != null) indicador.rotation = Camera.main.transform.rotation;
        }

        Keyboard teclado = Keyboard.current;
        if (teclado == null || Time.timeScale == 0f || !teclado.eKey.wasPressedThisFrame || DialogoUI3D.instancia == null) return;
        if (FichaCientifica.PuedeCerrarse) return;   // esa E cierra la ficha de la bacteria

        if (!hablando && jugadorCerca)
        {
            hablando = true;
            indice = 0;
            // Se queda quieto mientras habla (si siguiera nadando, se alejaría y cortaría la conversación)
            if (nado != null) nado.enabled = false;
            DialogoUI3D.instancia.MostrarPrompt(false);
            Mostrar();
        }
        else if (hablando)
        {
            if (DialogoUI3D.instancia.CompletarSiEscribiendo()) return; // E completa la frase que se está escribiendo
            indice++;
            if (indice < dialogos.Length) Mostrar();
            else Terminar();
        }
    }

    void Mostrar()
    {
        bool ultima = indice == dialogos.Length - 1;
        DialogoUI3D.instancia.Mostrar(nombreNPC, colorNombre, dialogos[indice], ultima ? "[E] salir" : "[E] continuar", caras);
    }

    // Al cargar una partida: ya habías hablado con este animal
    public void MarcarHablado() { YaHablo = true; }

    void Terminar()
    {
        hablando = false;
        YaHablo = true;
        if (nado != null) nado.enabled = true;
        DialogoUI3D.instancia.Ocultar();
        if (jugadorCerca) DialogoUI3D.instancia.MostrarPrompt(true);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        jugadorCerca = true;
        if (!hablando && DialogoUI3D.instancia != null) DialogoUI3D.instancia.MostrarPrompt(true);
    }

    void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        jugadorCerca = false;
        if (DialogoUI3D.instancia != null) DialogoUI3D.instancia.MostrarPrompt(false);
        // Si se aleja a mitad de la conversación, igual cuenta como que habló (no se queda trabado)
        if (hablando) Terminar();
    }

    Transform CrearIndicador()
    {
        GameObject go = new GameObject("Indicador !");
        TextMesh t = go.AddComponent<TextMesh>();
        t.text = "!";
        t.fontSize = 64;
        t.characterSize = 0.08f;
        t.anchor = TextAnchor.MiddleCenter;
        t.color = new Color(1f, 0.9f, 0.3f);
        // Un TextMesh sin fuente no se dibuja: se usa la que trae Unity
        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.font = fuente;
        go.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;
        return go.transform;
    }

    void OnDestroy()
    {
        if (indicador != null) Destroy(indicador.gameObject);
    }
}
