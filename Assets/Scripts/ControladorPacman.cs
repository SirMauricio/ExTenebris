using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorMovimientoExamen : MonoBehaviour
{
    // La velocidad constante a la que se moverá el personaje.
    public float velocidad = 5f;

    // La dirección actual de movimiento (Vector2)
    private Vector2 direccionActual = Vector2.right; // Empieza moviéndose hacia la derecha

    // El input del jugador (guardado para decidir la nueva dirección)
    private Vector2 direccionInput;

    // Referencia al Rigidbody2D
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Aseguramos que el movimiento inicial se ejecute
        rb.linearVelocity = direccionActual * velocidad;
    }

    // Este método es llamado por el componente Player Input (Input System).
    public void OnMover(InputAction.CallbackContext context)
    {
        // Solo guardamos la dirección solicitada por el jugador
        direccionInput = context.ReadValue<Vector2>();
    }

    // Usamos FixedUpdate para la física, ya que estamos manipulando el Rigidbody2D
    void FixedUpdate()
    {
        // 1. Obtener la nueva dirección solicitada (si existe)
        // Solo cambiamos si hay un input que no es (0, 0)
        if (direccionInput != Vector2.zero)
        {
            // Opcional: Para el movimiento estricto de Pac-Man (sin diagonales),
            // puedes priorizar un eje. Aquí priorizamos el eje más fuerte del input.
            Vector2 nuevaDireccion;
            if (Mathf.Abs(direccionInput.x) > Mathf.Abs(direccionInput.y))
            {
                // El jugador quiere moverse horizontalmente
                nuevaDireccion = new Vector2(direccionInput.x, 0).normalized;
            }
            else
            {
                // El jugador quiere moverse verticalmente
                nuevaDireccion = new Vector2(0, direccionInput.y).normalized;
            }

            if (nuevaDireccion != Vector2.zero && nuevaDireccion != direccionActual)
            {
                //cambiar de dirección cuando la nueva
                // dirección es perpendicular (un giro de 90 grados, como en Pac-Man)

                if (Vector2.Dot(direccionActual, nuevaDireccion) == 0f)
                {

                    direccionActual = nuevaDireccion;

                    rb.linearVelocity = direccionActual * velocidad;

                    RotarSprite(direccionActual);
                }
            }
        }

        // El movimiento se maneja aplicando velocidad constante al Rigidbody2D,
        // no con transform.Translate() en Update().
    }

    private void RotarSprite(Vector2 direccion)
    {
        if (direccion == Vector2.right)
            transform.rotation = Quaternion.Euler(0, 0, 0); // Derecha
        else if (direccion == Vector2.left)
            transform.rotation = Quaternion.Euler(0, 0, 180); // Izquierda
        else if (direccion == Vector2.up)
            transform.rotation = Quaternion.Euler(0, 0, 90); // Arriba
        else if (direccion == Vector2.down)
            transform.rotation = Quaternion.Euler(0, 0, -90); // Abajo
    }
}