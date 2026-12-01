using UnityEngine;

public enum TipoRecolectable
{
    Bacteria,        // Ideonella sakaiensis: con 2 se desbloquea el dash, con 3 el disparo doble
    BurbujaOxigeno   // Repara 1 de casco
}

// Objeto que el submarino recoge al tocarlo. Flota y gira para llamar la atención.
// Necesita un Collider con "Is Trigger".
public class Recolectable3D : MonoBehaviour
{
    public static int BacteriasRecogidas { get; private set; }

    public TipoRecolectable tipo = TipoRecolectable.Bacteria;
    // (Los datos científicos de cada bacteria están en FichaCientifica, en el HUD)

    [Header("Animación")]
    public float velocidadGiro = 60f;
    public float alturaFlotar = 0.25f;

    private Vector3 posicionInicial;

    // Para la partida guardada: así se sabe qué bacterias ya recogiste
    public string Id { get; private set; }

    void Awake()
    {
        posicionInicial = transform.position;
        Id = ProgresoJuego3D.Id(name, posicionInicial);
    }

    // Al cargar una partida: cuántas bacterias llevabas
    public static void FijarConteo(int n) { BacteriasRecogidas = n; }

    // Se reinicia el conteo al cargar el juego (por si Unity no recarga los datos estáticos)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        BacteriasRecogidas = 0;
        // También al reiniciar el nivel o volver desde el menú (el nivel empieza sin bacterias)
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += (escena, modo) => BacteriasRecogidas = 0;
    }

    void Update()
    {
        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
        transform.position = posicionInicial + Vector3.up * Mathf.Sin(Time.time * 2f) * alturaFlotar;
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;

        if (tipo == TipoRecolectable.Bacteria)
        {
            BacteriasRecogidas++;
            ProgresoJuego3D.BacteriaRecogida(Id);
            AudioManager.Sonar(Sonido.RecogerBacteria);

            // Mismas reglas que el juego 2D
            string habilidad = null;
            SubmarinoMovimiento3D mov = otro.GetComponent<SubmarinoMovimiento3D>();
            SubmarinoDisparo3D disp = otro.GetComponent<SubmarinoDisparo3D>();
            if (BacteriasRecogidas >= 2 && mov != null && !mov.dashDesbloqueado)
            {
                mov.dashDesbloqueado = true;
                AudioManager.Sonar(Sonido.Desbloqueo);
                habilidad = "¡DASH DESBLOQUEADO!  (tecla 1 o clic derecho)";
                HUDSubmarino.Anunciar(HUDSubmarino.PoderNuevo.Dash);
            }
            if (BacteriasRecogidas >= 3 && disp != null && !disp.habilidadDesbloqueada)
            {
                disp.habilidadDesbloqueada = true;
                AudioManager.Sonar(Sonido.Desbloqueo);
                habilidad = "¡DISPARO DOBLE DISOLVENTE!  (tecla 2 o K)";
                HUDSubmarino.Anunciar(HUDSubmarino.PoderNuevo.DisparoDoble);
            }

            // Dato científico en pantalla + contador (sin ficha, como en la escena de prueba: aviso al centro)
            if (FichaCientifica.Existe) FichaCientifica.BacteriaRecogida(BacteriasRecogidas, habilidad);
            else MensajePantalla.Mostrar(habilidad ?? "Bacteria Ideonella recogida (" + BacteriasRecogidas + ")");
        }
        else
        {
            SubmarinoSalud3D salud = otro.GetComponent<SubmarinoSalud3D>();
            if (salud != null) salud.Curar(1);
        }

        Destroy(gameObject);
    }
}
