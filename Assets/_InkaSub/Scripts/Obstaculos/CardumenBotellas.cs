using System.Collections;
using UnityEngine;

// OBSTÁCULO: un cardumen de botellas PET que cruza embistiendo en línea recta
// (como los tiburones de Crash). Primero aparece un AVISO parpadeando donde van a salir,
// y luego pasan las botellas. Si una te toca, pierdes 1 de casco.
//
// Cómo se usa: pon este script en un objeto con un Box Collider "Is Trigger" (la zona donde
// se activa). Las botellas salen desde "origen" y viajan hacia su flecha AZUL (eje Z).
public class CardumenBotellas : MonoBehaviour
{
    [Header("De dónde salen y hacia dónde van")]
    [Tooltip("Punto de salida. Las botellas viajan hacia su flecha azul (eje Z)")]
    public Transform origen;
    [Tooltip("Distancia que recorren antes de desaparecer")]
    public float distancia = 40f;

    [Header("Cardumen")]
    public int cantidad = 7;
    public float velocidad = 14f;
    [Tooltip("Qué tan desordenado viene el grupo (metros hacia los lados)")]
    public float dispersion = 2.5f;
    [Tooltip("Separación en tiempo entre una botella y la siguiente")]
    public float separacion = 0.12f;
    [Tooltip("Tamaño de cada botella")]
    public float tamanioBotella = 0.9f;

    [Header("Ritmo")]
    [Tooltip("Segundos de aviso antes de que salgan")]
    public float tiempoAviso = 1.2f;
    [Tooltip("Cada cuántos segundos vuelve a pasar un cardumen mientras estés en la zona")]
    public float intervalo = 4f;

    [Header("Aspecto")]
    public Material materialBotella;
    public Material materialTapa;
    [Tooltip("Objeto que parpadea como aviso (por ejemplo, un círculo rojo). Si está vacío se crea uno")]
    public GameObject aviso;

    private bool jugadorDentro = false;
    private Coroutine rutina;

    void Start()
    {
        if (origen == null) origen = transform;
        if (aviso == null) aviso = CrearAviso();
        aviso.SetActive(false);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        jugadorDentro = true;
        if (rutina == null) rutina = StartCoroutine(Ciclo());
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.CompareTag("Player")) jugadorDentro = false;
    }

    IEnumerator Ciclo()
    {
        while (jugadorDentro)
        {
            // Aviso parpadeante
            AudioManager.Sonar(Sonido.AvisoEnemigo);
            float t = 0f;
            while (t < tiempoAviso)
            {
                aviso.SetActive(Mathf.Repeat(t, 0.25f) < 0.15f);
                t += Time.deltaTime;
                yield return null;
            }
            aviso.SetActive(false);

            // ¡Ahí vienen!
            for (int i = 0; i < cantidad; i++)
            {
                LanzarBotella();
                yield return new WaitForSeconds(separacion);
            }

            yield return new WaitForSeconds(intervalo);
        }
        rutina = null;
    }

    void LanzarBotella()
    {
        Vector3 lado = Random.insideUnitCircle * dispersion;
        Vector3 inicio = origen.position + origen.right * lado.x + origen.up * lado.y;

        GameObject b = new GameObject("BotellaPET");
        b.transform.SetPositionAndRotation(inicio, origen.rotation);
        b.tag = "Enemigo";

        // Cuerpo (cápsula) acostado a lo largo de la dirección de viaje + tapa
        GameObject cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Destroy(cuerpo.GetComponent<Collider>());
        cuerpo.transform.SetParent(b.transform, false);
        cuerpo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        cuerpo.transform.localScale = new Vector3(0.35f, 0.5f, 0.35f) * tamanioBotella;
        if (materialBotella != null) cuerpo.GetComponent<Renderer>().sharedMaterial = materialBotella;

        GameObject tapa = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(tapa.GetComponent<Collider>());
        tapa.transform.SetParent(b.transform, false);
        tapa.transform.localPosition = new Vector3(0f, 0f, 0.55f * tamanioBotella);
        tapa.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        tapa.transform.localScale = new Vector3(0.18f, 0.06f, 0.18f) * tamanioBotella;
        if (materialTapa != null) tapa.GetComponent<Renderer>().sharedMaterial = materialTapa;

        SphereCollider col = b.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.35f * tamanioBotella;
        Rigidbody rb = b.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        BotellaPET botella = b.AddComponent<BotellaPET>();
        botella.velocidad = velocidad * Random.Range(0.9f, 1.1f);
        botella.tiempoDeVida = distancia / Mathf.Max(0.1f, velocidad);
    }

    GameObject CrearAviso()
    {
        GameObject a = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        a.name = "AvisoCardumen";
        Destroy(a.GetComponent<Collider>());
        a.transform.SetParent(origen, false);
        a.transform.localScale = Vector3.one * 1.2f;
        Renderer r = a.GetComponent<Renderer>();
        Shader s = Shader.Find("Universal Render Pipeline/Unlit");
        if (s != null) { r.material = new Material(s); r.material.SetColor("_BaseColor", new Color(1f, 0.2f, 0.1f)); }
        return a;
    }

    void OnDrawGizmos()
    {
        Transform o = origen != null ? origen : transform;
        Gizmos.color = new Color(1f, 0.4f, 0.2f);
        Gizmos.DrawWireSphere(o.position, dispersion);
        Gizmos.DrawRay(o.position, o.forward * distancia);
    }
}
