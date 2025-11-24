using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // --- VARIABLES DE SEGUIMIENTO ---
    // Referencia al Transform del jugador (se asigna automáticamente en Start)
    public Transform target;

    // Qué tan rápido la cámara debe alcanzar al jugador (suavizado)
    [Range(0.01f, 1.0f)]
    public float smoothing = 0.125f;

    // Offset: Ajuste de posición (útil para la posición Z)
    public Vector3 offset;

    // --- VARIABLES DE LÍMITE DEL MAPA ---
    // Define las coordenadas mínimas y máximas que la cámara puede alcanzar.
    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    // Busca al jugador al inicio de la escena (soluciona el cambio de escena).
    void Start()
    {
        // 1. Intenta encontrar el objeto con la etiqueta "Player"
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            // 2. Si lo encuentra, asigna su Transform como el objetivo
            target = player.transform;
        }
        else
        {
            Debug.LogError("¡ERROR! El objeto con la etiqueta 'Player' no se encontró en la escena.");
        }
    }

    // Se ejecuta al final del ciclo de juego, después de que el jugador se ha movido.
    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // 1. Calcular la posición deseada (posición del jugador + offset)
        Vector3 desiredPosition = target.position + offset;

        // 2. Aplicar el suavizado (Lerp)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothing);

        // 3. APLICAR LÍMITES (CLAMPEO)
        // Restringe el valor de X entre minX y maxX
        float clampedX = Mathf.Clamp(smoothedPosition.x, minX, maxX);

        // Restringe el valor de Y entre minY y maxY
        float clampedY = Mathf.Clamp(smoothedPosition.y, minY, maxY);

        // 4. Aplicar la posición final (usando los valores restringidos)
        // La Z se mantiene controlada por el offset inicial.
        transform.position = new Vector3(clampedX, clampedY, smoothedPosition.z);
    }
}