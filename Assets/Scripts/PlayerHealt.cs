using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // Variables Necesarias
    // Necesitamos el Rigidbody2D para manipular la física durante el respawn
    [SerializeField] private Rigidbody2D rb2D;
    private Vector3 puntoDeRespawn; // Almacena la última posición de checkpoint/inicio

    private void Awake()
    {
        // Obtener el Rigidbody2D (debe estar en el mismo GameObject)
        rb2D = GetComponent<Rigidbody2D>();

        // Inicializa el punto de respawn al inicio del juego
        EstablecerPuntoDeRespawn(transform.position);
    }

    // Función Pública para Guardar la Posición de Respawn
    public void EstablecerPuntoDeRespawn(Vector3 nuevaPosicion)
    {
        puntoDeRespawn = nuevaPosicion;
        Debug.Log("Punto de Respawn actualizado a: " + nuevaPosicion);
    }

    // Función Pública para Ejecutar el Respawn
    public void Respawnear()
    {
        // 1. Detener el movimiento y las físicas inmediatamente
        if (rb2D != null)
        {
            rb2D.linearVelocity = Vector2.zero;
            rb2D.angularVelocity = 0f;
        }

        // 2. Mover al personaje al punto de respawn
        transform.position = puntoDeRespawn;

        // Opcional: Podrías añadir lógica de invulnerabilidad o resetear la vida aquí.

        Debug.Log("Jugador reaparecido en: " + puntoDeRespawn);
    }

    // Opcional: Lógica para "morir" 
    public void Morir()
    {
        // Lógica de animación de muerte, sonidos, etc.
        Respawnear();
    }
}