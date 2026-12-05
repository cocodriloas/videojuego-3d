using System.Collections;
using UnityEngine;

// Blanco de práctica para probar el disparo mientras no hay enemigos 3D.
// Parpadea al recibir daño, se destruye al quedarse sin vida y flota un poco.
// Cuando tengamos los enemigos de verdad, este script se puede borrar.
public class ObjetivoPrueba : MonoBehaviour, IDañable
{
    public int vida = 3;
    public float alturaFlotar = 0.3f;
    public float velocidadFlotar = 1.5f;

    private Vector3 posicionInicial;
    private Renderer[] renderers;
    private float desfase;

    void Start()
    {
        posicionInicial = transform.position;
        renderers = GetComponentsInChildren<Renderer>();
        desfase = Random.value * 10f;
    }

    void Update()
    {
        transform.position = posicionInicial + Vector3.up * Mathf.Sin((Time.time + desfase) * velocidadFlotar) * alturaFlotar;
    }

    public void RecibirDaño(int cantidad)
    {
        vida -= cantidad;
        AudioManager.Sonar(vida > 0 ? Sonido.EnemigoGolpeado : Sonido.EnemigoMuere);
        if (vida <= 0) Destroy(gameObject);
        else StartCoroutine(Parpadeo());
    }

    IEnumerator Parpadeo()
    {
        foreach (Renderer r in renderers) r.enabled = false;
        yield return new WaitForSeconds(0.08f);
        foreach (Renderer r in renderers) if (r != null) r.enabled = true;
    }
}
