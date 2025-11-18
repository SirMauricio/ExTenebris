using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Referencia al Transform del jugador (que seguirá la cámara)
    public Transform target;

    // Qué tan rápido la cámara debe alcanzar al jugador (para suavizar el movimiento)
    // Valores típicos: 0.1f a 0.5f.
    [Range(0.01f, 1.0f)]
    public float smoothing = 0.125f;

    // Opcional: Offset para que el jugador no quede exactamente en el centro
    public Vector3 offset;

    // Usamos LateUpdate para asegurar que el jugador se mueva primero en Update/FixedUpdate, 
    // y luego la cámara lo sigue.
    void LateUpdate()
    {
        // 1. Calcular la posición deseada de la cámara
        // La posición deseada es la posición del jugador + el offset
        Vector3 desiredPosition = target.position + offset;

        // 2. Aplicar el suavizado (Lerp)
        // Lerp mueve gradualmente de la posición actual (transform.position) 
        // a la posición deseada (desiredPosition).
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothing);

        // 3. Aplicar la posición suavizada a la cámara
        transform.position = smoothedPosition;

        // Opcional: Si necesitas que la cámara solo siga en X y Y, y mantenga su Z original:
        // smoothedPosition.z = transform.position.z; 
        // transform.position = smoothedPosition;
    }
}