using UnityEngine;

// Cada botella del cardumen: avanza recto, gira un poco y daña al submarino si lo toca.
public class BotellaPET : MonoBehaviour
{
    public float velocidad = 14f;
    public float tiempoDeVida = 3f;
    private float giro;

    void Start()
    {
        giro = Random.Range(-360f, 360f);
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        transform.position += transform.forward * velocidad * Time.deltaTime;
        // Giran sobre su propio eje mientras avanzan
        if (transform.childCount > 0)
            foreach (Transform hijo in transform) hijo.Rotate(0f, 0f, giro * Time.deltaTime, Space.Self);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        SubmarinoSalud3D salud = otro.GetComponent<SubmarinoSalud3D>();
        if (salud != null) salud.RecibirDaño(1);
        Destroy(gameObject);
    }
}
