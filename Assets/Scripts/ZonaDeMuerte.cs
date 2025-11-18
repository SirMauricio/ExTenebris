using UnityEngine;

public class ZonaDeMuerte : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Chequea si el objeto que colisionó es el jugador (usando la etiqueta "Player")
        if (other.CompareTag("Player"))
        {
            // 2. Intenta obtener el script PlayerHealth del objeto del jugador
            PlayerHealth jugadorSalud = other.GetComponent<PlayerHealth>();

            if (jugadorSalud != null)
            {
                // 3. Llama a la función Morir() en el script de salud del jugador.
                // Morir() a su vez llamará a Respawnear()
                jugadorSalud.Morir();
            }
        }
    }
}