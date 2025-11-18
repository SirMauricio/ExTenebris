using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorMovimiento : MonoBehaviour
{
    // La velocidad a la que se moverá el personaje, visible en el Inspector de Unity.
    public float velocidad = 5f;

    // Esta variable almacenará la dirección de movimiento (un Vector2) leída desde el Input System.
    private Vector2 direccionMovimiento;

    // Este método es llamado por el componente Player Input cuando la acción "Mover" se realiza.
    // La palabra clave "context" contiene toda la información sobre la entrada que ocurrió.
    public void OnMover(InputAction.CallbackContext context)
    {
        // lee el valor del input como un Vector2. Para WASD, esto será (-1, 0), (1, 0), (0, -1), (0, 1), etc.
        // Si se presionan dos teclas (ej. W y A), el valor será (-1, 1), permitiendo movimiento diagonal.
        direccionMovimiento = context.ReadValue<Vector2>();
        Debug.Log("Dirección de movimiento: " + direccionMovimiento);
    }

    // El método Update se llama una vez por fotograma.
    void Update()
    {
        // Usa transform.Translate para mover el GameObject.
        // Se multiplica la dirección de movimiento por la velocidad y Time.deltaTime para asegurar
        // que el movimiento sea suave e independiente de la tasa de fotogramas (FPS).
        transform.Translate(direccionMovimiento * velocidad * Time.deltaTime);

        // --- Lógica opcional para rotar el sprite ---
        // Esto asume que el sprite está mirando hacia la derecha por defecto.
        // Solo para 2D. Para 3D, el enfoque sería diferente.
        // Si el personaje se mueve hacia la izquierda, rota el sprite en el eje X.
        if (direccionMovimiento.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        // Si se mueve hacia la derecha, vuelve a la rotación normal.
        else if (direccionMovimiento.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
}