using System.Collections;
using UnityEngine;

// Trampa de pared (como las trampas de flechas de las películas): una boquilla metida en la roca.
// Primero se pone NARANJA y suena (aviso para esquivar); después dispara botellas de plástico
// que cruzan el túnel de pared a pared. Solo funciona cuando el submarino está cerca.
// Va en un objeto pegado a la pared; su flecha azul (Z) apunta hacia el otro lado del túnel.
public class TrampaBotellas : MonoBehaviour
{
    public float intervalo = 3.2f;
    public float desfase = 0f;
    public float tiempoAviso = 0.9f;
    public int botellasPorDisparo = 2;
    public float velocidad = 9f;
    public float distanciaActivacion = 20f;
    [Tooltip("Hasta dónde llegan las botellas (el ancho del túnel): después desaparecen en la otra pared")]
    public float alcance = 9f;
    public Material materialBotella, materialTapa, materialAviso;
    [Tooltip("El aro que brilla en naranja antes de disparar")]
    public Renderer aro;
    public Light luz;

    private Transform jugador;
    private MaterialPropertyBlock bloque;

    void Start()
    {
        bloque = new MaterialPropertyBlock();
        Brillo(0f);
        StartCoroutine(Ciclo());
    }

    IEnumerator Ciclo()
    {
        yield return new WaitForSeconds(desfase);
        while (true)
        {
            if (jugador == null && SubmarinoSalud3D.instancia != null) jugador = SubmarinoSalud3D.instancia.transform;
            if (jugador == null || Vector3.Distance(jugador.position, transform.position) > distanciaActivacion)
            {
                yield return new WaitForSeconds(0.5f);
                continue;
            }
            // Aviso: el aro se enciende y parpadea cada vez más rápido
            AudioManager.Sonar(Sonido.AvisoEnemigo);
            for (float t = 0f; t < tiempoAviso; t += Time.deltaTime)
            {
                float k = t / tiempoAviso;
                Brillo(Mathf.Abs(Mathf.Sin(t * Mathf.Lerp(8f, 26f, k))) * (0.4f + k * 0.6f));
                yield return null;
            }
            Brillo(1f);
            for (int i = 0; i < botellasPorDisparo; i++)
            {
                Disparar();
                yield return new WaitForSeconds(0.18f);
            }
            AudioManager.Sonar(Sonido.DisparoEnemigo);
            yield return new WaitForSeconds(0.15f);
            Brillo(0f);
            yield return new WaitForSeconds(Mathf.Max(0.3f, intervalo - tiempoAviso));
        }
    }

    void Brillo(float k)
    {
        if (luz != null) luz.intensity = k * 4f;
        if (aro == null) return;
        aro.GetPropertyBlock(bloque);
        bloque.SetColor("_BaseColor", Color.Lerp(new Color(0.25f, 0.12f, 0.05f), new Color(1f, 0.55f, 0.1f), k));
        bloque.SetColor("_EmissionColor", new Color(1f, 0.45f, 0.05f) * k * 3f);
        aro.SetPropertyBlock(bloque);
    }

    void Disparar()
    {
        GameObject b = new GameObject("Botella PET");
        b.transform.position = transform.position + transform.forward * 0.6f + Random.insideUnitSphere * 0.15f;
        b.transform.rotation = transform.rotation;
        GameObject cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Destroy(cuerpo.GetComponent<Collider>());
        cuerpo.transform.SetParent(b.transform, false);
        cuerpo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        cuerpo.transform.localScale = new Vector3(0.32f, 0.45f, 0.32f);
        if (materialBotella != null) cuerpo.GetComponent<Renderer>().sharedMaterial = materialBotella;
        GameObject tapa = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(tapa.GetComponent<Collider>());
        tapa.transform.SetParent(b.transform, false);
        tapa.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        tapa.transform.localPosition = new Vector3(0f, 0f, 0.5f);
        tapa.transform.localScale = new Vector3(0.16f, 0.05f, 0.16f);
        if (materialTapa != null) tapa.GetComponent<Renderer>().sharedMaterial = materialTapa;
        SphereCollider col = b.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.32f;
        Rigidbody rb = b.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        BotellaPET p = b.AddComponent<BotellaPET>();
        p.velocidad = velocidad;
        p.tiempoDeVida = alcance / Mathf.Max(0.1f, velocidad);
    }
}
