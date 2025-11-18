using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activado = false; // Bandera para que el checkpoint solo se active una vez

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Chequea si el objeto que colisionó es el jugador y si el checkpoint no está activo
        if (!activado && other.CompareTag("Player"))
        {
            // 2. Intenta obtener el script PlayerHealth del objeto del jugador
            PlayerHealth jugadorSalud = other.GetComponent<PlayerHealth>();

            if (jugadorSalud != null)
            {
                // 3. Actualiza el punto de respawn del jugador a la posición de este checkpoint
                jugadorSalud.EstablecerPuntoDeRespawn(transform.position);

                // Marca el checkpoint como activado
                activado = true;

                // Opcional: Código visual para mostrar que el checkpoint se activó
                // Por ejemplo, cambiar el sprite o el color.
                // GetComponent<SpriteRenderer>()?.color = Color.green;
            }
        }
    }
}