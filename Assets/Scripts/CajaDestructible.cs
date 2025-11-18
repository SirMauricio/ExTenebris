using UnityEngine;

public class CajaDestructible : MonoBehaviour, IDamagable
{
    public int salud = 3;
    public int puntosAlDestruir = 100;

    // Sprites para los diferentes estados de daño (ej: normal, dañado1, dañado2, roto)
    public Sprite[] spritesDeDano;

    // SpriteRenderer para cambiar la apariencia de la caja
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Tiempo que la caja permanece "rota" antes de desaparecer
    public float tiempoHastaDesaparecer = 0.5f;

    private PlayerScoreManager scoreManager;

    void Awake() // Cambiado a Awake para obtener componentes antes de Start
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Si el SpriteRenderer está en un hijo (como el del jugador),
        // necesitarías buscarlo así:
        // spriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
        // O si está en un GameObject específico (como hicimos con el jugador):
        // public SpriteRenderer spriteRendererVisual; // y lo asignas en Inspector
        // spriteRenderer = spriteRendererVisual;


        // Asumimos que el primer sprite en el array es el estado inicial.
        if (spritesDeDano != null && spritesDeDano.Length > 0)
        {
            spriteRenderer.sprite = spritesDeDano[0];
        }

        // Buscar el ScoreManager
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            scoreManager = player.GetComponent<PlayerScoreManager>();
        }
        if (scoreManager == null)
        {
            Debug.LogError("PlayerScoreManager no encontrado en el objeto 'Player'. No se otorgarán puntos.");
        }
    }

    public void RecibirDano(int cantidadDano)
    {
        salud -= cantidadDano;
        Debug.Log(gameObject.name + " recibió daño. Salud restante: " + salud);

        // Actualizar el sprite según el daño recibido
        ActualizarSpriteDeDano();

        if (salud <= 0)
        {
            DestruirCaja();
        }
    }

    // EN CajaDestructible.cs

    private void ActualizarSpriteDeDano()
    {
        // Verifica que tengamos sprites cargados y que el componente exista.
        if (spritesDeDano == null || spritesDeDano.Length == 0 || spriteRenderer == null)
        {
            return;
        }

        // Lógica de Mapeo (Si Salud Inicial es 3 y tienes 3 Sprites):
        // La salud va de 3, 2, 1. El índice del array va de 0, 1, 2.
        // Index = 3 - Salud
        // Salud 3 -> Index 0
        // Salud 2 -> Index 1
        // Salud 1 -> Index 2

        int spriteIndex = 3 - salud; // Asumiendo que la salud inicial es 3

        // Aseguramos que el índice esté dentro de los límites [0, 2]
        spriteIndex = Mathf.Clamp(spriteIndex, 0, spritesDeDano.Length - 1);

        // Si la salud es 0, no entra aquí, ya que DestruirCaja() maneja el sprite final.

        spriteRenderer.sprite = spritesDeDano[spriteIndex];
    }

    private void DestruirCaja()
    {
        // 1. Otorgar puntos
        if (scoreManager != null)
        {
            scoreManager.AñadirPuntos(puntosAlDestruir);
        }

        // Lógica de destrucción visual
        Debug.Log(gameObject.name + " destruida! Esperando para desaparecer.");

        // Asegurarse de que el último sprite (el de "roto") esté visible
        if (spritesDeDano != null && spritesDeDano.Length > 0 && spriteRenderer != null)
        {
            spriteRenderer.sprite = spritesDeDano[spritesDeDano.Length - 1]; // Último sprite del array = roto
        }

        // 2. Desactivar el Collider 2D para que el jugador no colisione más con la caja "rota".
        // Esto es importante si la caja se queda un momento antes de desaparecer.
        Collider2D boxCollider = GetComponent<Collider2D>();
        if (boxCollider != null)
        {
            boxCollider.enabled = false;
        }

        // 3. Eliminar el objeto después del tiempo definido
        Destroy(gameObject, tiempoHastaDesaparecer); // Destruye el objeto después de 'tiempoHastaDesaparecer' segundos.
    }
}
