using System.Collections;
using UnityEngine;

// OBSTÁCULO: compactadora de basura. Dos bloques de plástico compactado que se cierran y se
// abren con ritmo (como las trampas que aplastan en Crash). Hay que pasar cuando están abiertos.
// Si te atrapan al cerrarse, pierdes casco y vuelves al "puntoSeguro".
//
// Estructura: este objeto en el centro del paso, con dos hijos (bloqueA y bloqueB) que se
// mueven hacia el centro a lo largo de "eje" (por defecto, arriba/abajo).
public class Compactadora : MonoBehaviour
{
    [Header("Bloques")]
    public Transform bloqueA;
    public Transform bloqueB;
    [Tooltip("Dirección en la que se separan los bloques (local). (0,1,0) = arriba y abajo")]
    public Vector3 eje = Vector3.up;
    [Tooltip("Distancia de cada bloque al centro cuando está abierto")]
    public float separacionAbierto = 4f;
    [Tooltip("Distancia de cada bloque al centro cuando está cerrado (medio tamaño del bloque)")]
    public float separacionCerrado = 1.5f;

    [Header("Ritmo (segundos)")]
    public float tiempoAbierto = 2f;
    [Tooltip("Tiembla antes de cerrarse: es el aviso")]
    public float tiempoAviso = 0.5f;
    public float tiempoCerrar = 0.2f;
    public float tiempoCerrado = 0.6f;
    public float tiempoAbrir = 0.8f;
    [Tooltip("Para que varias compactadoras seguidas no vayan al mismo tiempo")]
    public float desfaseInicial = 0f;

    [Header("Daño")]
    public int danio = 1;
    [Tooltip("Tamaño de la zona aplastada (local) cuando se cierra")]
    public Vector3 zonaAplastada = new Vector3(2f, 2f, 3f);
    [Tooltip("A dónde se manda al submarino si lo aplasta")]
    public Transform puntoSeguro;
    [Tooltip("Si el hueco entre bloques es menor que esto, el submarino ya no cabe")]
    public float tamanioSubmarino = 1.8f;

    private float separacion;

    void Start()
    {
        separacion = separacionAbierto;
        Colocar(0f);
        StartCoroutine(Ciclo());
    }

    IEnumerator Ciclo()
    {
        yield return new WaitForSeconds(desfaseInicial);
        while (true)
        {
            yield return new WaitForSeconds(tiempoAbierto);

            // Aviso: tiembla
            float t = 0f;
            while (t < tiempoAviso)
            {
                t += Time.deltaTime;
                Colocar(Mathf.Sin(t * 60f) * 0.08f);
                yield return null;
            }

            yield return Mover(separacionAbierto, separacionCerrado, tiempoCerrar, true);
            AudioManager.Sonar(Sonido.Garra);
            yield return new WaitForSeconds(tiempoCerrado);
            yield return Mover(separacionCerrado, separacionAbierto, tiempoAbrir);
        }
    }

    // cerrando = true: mientras se cierra, revisa CADA cuadro si el submarino ya no cabe en el
    // hueco. Así el aplastamiento depende del ritmo y no de cómo la física empuje al submarino.
    IEnumerator Mover(float desde, float hasta, float duracion, bool cerrando = false)
    {
        float t = 0f;
        bool aplasto = false;
        while (t < duracion)
        {
            t += Time.deltaTime;
            separacion = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracion));
            Colocar(0f);
            float hueco = 2f * (separacion - separacionCerrado);
            if (cerrando && !aplasto && hueco < tamanioSubmarino)
            {
                aplasto = true;
                Aplastar();
            }
            yield return null;
        }
        if (cerrando && !aplasto) Aplastar();
        separacion = hasta;
        Colocar(0f);
    }

    void Colocar(float temblor)
    {
        Vector3 e = eje.normalized;
        if (bloqueA != null) bloqueA.localPosition = e * (separacion + temblor);
        if (bloqueB != null) bloqueB.localPosition = -e * (separacion - temblor);
    }

    void Aplastar()
    {
        Collider[] dentro = Physics.OverlapBox(transform.position, zonaAplastada * 0.5f, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider c in dentro)
        {
            if (!c.CompareTag("Player")) continue;
            SubmarinoSalud3D salud = c.GetComponent<SubmarinoSalud3D>();
            if (salud != null) salud.RecibirDaño(danio);

            // Lo saca de entre los bloques
            Rigidbody rb = c.attachedRigidbody;
            Vector3 destino = puntoSeguro != null ? puntoSeguro.position : transform.position - transform.right * 4f;
            if (rb != null) { rb.position = destino; rb.linearVelocity = Vector3.zero; }
            c.transform.position = destino;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.4f);
        Gizmos.DrawWireCube(Vector3.zero, zonaAplastada);
    }
}
