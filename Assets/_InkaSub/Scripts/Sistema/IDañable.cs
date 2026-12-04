// Cualquier cosa que pueda recibir daño de un proyectil: enemigos, el jefe, los ojos del jefe,
// objetos rompibles... Basta con que su script implemente esta interfaz.
public interface IDañable
{
    void RecibirDaño(int cantidad);
}
