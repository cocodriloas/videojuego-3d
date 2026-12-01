using System.Collections;
using UnityEngine;

// Compuerta que se ABRE (se hunde en el piso) y se CIERRA (sube) con animación.
// La usan GeneradorOleadas3D (te encierra durante las oleadas) y los NPC
// (se abre cuando terminas de hablar con el animal que la cuida).
public class Barrera3D : MonoBehaviour
{
    [Header("Estado al empezar")]
    public bool empiezaCerrada = true;

    [Header("Animación")]
    [Tooltip("Marcado: al abrirse se ENCOGE hasta desaparecer (para compuertas acostadas o inclinadas). Desmarcado: se HUNDE en el piso")]
    public bool encoger = false;
    [Tooltip("Cuánto se hunde al abrirse (normalmente, su propia altura)")]
    public float distanciaHundir = 9f;
    public float duracion = 0.6f;

    [Header("Se abre sola al terminar de hablar con este NPC (opcional)")]
    public NPCDialogo3D npcRequerido;
    [Tooltip("Mensaje si chocas con ella cerrada")]
    public string mensajeAlChocar = "";

    private Vector3 posicionCerrada, escalaCerrada;
    private Renderer[] renderers;
    private Collider[] colisionadores;
    private bool abierta;
    private Coroutine animacion;
    private float ultimoAviso = -10f;

    public bool EstaAbierta => abierta;

    void Awake()
    {
        posicionCerrada = transform.position;
        escalaCerrada = transform.localScale;
        colisionadores = GetComponentsInChildren<Collider>();
        renderers = GetComponentsInChildren<Renderer>();
        abierta = !empiezaCerrada;
        if (abierta)
        {
            if (encoger) Visible(false);
            else transform.position = posicionCerrada + Vector3.down * distanciaHundir;
        }
        AplicarColisiones();
    }

    [Header("Campo de energía (transparente)")]
    [Tooltip("Color del campo: late suave y su dibujo se mueve; brilla más si el submarino lo toca")]
    public bool campoEnergia = false;
    public Color colorCampo = new Color(0.3f, 0.6f, 1f, 0.2f);
    private MaterialPropertyBlock bloqueCampo;
    private float brilloChoque;

    void Update()
    {
        if (!abierta && npcRequerido != null && npcRequerido.YaHablo) Abrir();
        if (campoEnergia) AnimarCampo();
    }

    void AnimarCampo()
    {
        if (bloqueCampo == null) bloqueCampo = new MaterialPropertyBlock();
        brilloChoque = Mathf.MoveTowards(brilloChoque, 0f, Time.deltaTime * 2f);
        float k = (Mathf.Sin(Time.time * 2.2f) + 1f) * 0.5f;
        Color c = colorCampo;
        c.a = colorCampo.a * (0.75f + k * 0.4f) + brilloChoque * 0.5f;
        // (las cajas del nivel ya tienen la textura en metros: solo se desplaza el dibujo)
        // El dibujo sube rápido y se mece de lado: se ve como una corriente de agua
        Vector4 st = new Vector4(1f, 1f, Mathf.Sin(Time.time * 0.6f) * 0.08f, Time.time * 0.45f);
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(bloqueCampo);
            bloqueCampo.SetColor("_BaseColor", c);
            bloqueCampo.SetVector("_BaseMap_ST", st);
            r.SetPropertyBlock(bloqueCampo);
        }
    }

    public void Abrir()
    {
        if (abierta) return;
        abierta = true;
        AplicarColisiones();
        AudioManager.Sonar(Sonido.Desbloqueo);
        if (encoger) Escalar(false);
        else Mover(posicionCerrada + Vector3.down * distanciaHundir);
    }

    // Al cargar una partida: queda abierta de inmediato, sin animación ni sonido
    public void AbrirAlInstante()
    {
        if (animacion != null) StopCoroutine(animacion);
        animacion = null;
        abierta = true;
        AplicarColisiones();
        if (encoger) { transform.localScale = new Vector3(0.02f, escalaCerrada.y, escalaCerrada.z); Visible(false); }
        else transform.position = posicionCerrada + Vector3.down * distanciaHundir;
    }

    public void Cerrar()
    {
        if (!abierta) return;
        abierta = false;
        AplicarColisiones();
        AudioManager.Sonar(Sonido.Garra);
        if (encoger) Escalar(true);
        else Mover(posicionCerrada);
    }

    void Mover(Vector3 destino)
    {
        if (animacion != null) StopCoroutine(animacion);
        animacion = StartCoroutine(RutinaMover(destino));
    }

    IEnumerator RutinaMover(Vector3 destino)
    {
        Vector3 inicio = transform.position;
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            // Tiembla un poco mientras se mueve (es pesada)
            Vector3 temblor = Random.insideUnitSphere * 0.04f;
            transform.position = Vector3.Lerp(inicio, destino, Mathf.SmoothStep(0f, 1f, t / duracion)) + temblor;
            yield return null;
        }
        transform.position = destino;
        animacion = null;
    }

    // Se encoge a lo largo (se "enrolla") hasta desaparecer, o vuelve a crecer al cerrarse
    void Escalar(bool cerrar)
    {
        if (animacion != null) StopCoroutine(animacion);
        animacion = StartCoroutine(RutinaEscalar(cerrar));
    }

    IEnumerator RutinaEscalar(bool cerrar)
    {
        Visible(true);
        Vector3 chica = new Vector3(0.02f, escalaCerrada.y, escalaCerrada.z);
        Vector3 desde = cerrar ? chica : escalaCerrada, hasta = cerrar ? escalaCerrada : chica;
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            transform.localScale = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracion));
            yield return null;
        }
        transform.localScale = hasta;
        if (!cerrar) Visible(false);
        animacion = null;
    }

    void Visible(bool v)
    {
        foreach (Renderer r in renderers) if (r != null) r.enabled = v;
    }

    void AplicarColisiones()
    {
        foreach (Collider c in colisionadores) if (c != null) c.enabled = !abierta;
    }

    void OnCollisionEnter(Collision colision)
    {
        if (!abierta && colision.gameObject.CompareTag("Player")) brilloChoque = 1f;
        if (abierta || string.IsNullOrEmpty(mensajeAlChocar) || !colision.gameObject.CompareTag("Player")) return;
        if (Time.time - ultimoAviso < 2.5f) return;
        ultimoAviso = Time.time;
        MensajePantalla.Mostrar(mensajeAlChocar);
    }
}
