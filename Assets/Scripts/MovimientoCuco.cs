using UnityEngine;

public class MovimientoCuco : MonoBehaviour
{
    // ... (Variables de Movimiento/Salto/Física)
    public float velocidad = 5f;
    public float fuerzaSalto = 3f; 
    public LayerMask capaSuelo;    
    public Transform chequeadorSuelo; 
    public float radioChequeo = 0.2f; 
    
    [SerializeField] private Rigidbody2D rb2D;
    private float entradaHorizontal;
    private bool quiereSaltar = false;

    public Sprite spriteIdle;        // Sprite cuando el jugador no se mueve.
    public Sprite spriteCorriendo;   // Sprite cuando el jugador se mueve horizontalmente.
    public Sprite spriteSaltando;    // Sprite cuando el jugador está en el aire (saltando/cayendo).

    public Transform puntoAtaque;      // Posición desde donde se chequeará el ataque.
    public float radioAtaque = 0.5f;   // Radio del círculo de ataque.
    public LayerMask capaEnemigo;       // Capa de los objetos que pueden ser atacados.

    private bool estaAtacando = false;       // Indica si el personaje está actualmente en un ciclo de ataque.
    public float duracionAtaque = 0.2f;      // Duración en segundos que debe durar el ataque (y el sprite).
    private float tiempoRestanteAtaque = 0f; // Contador para rastrear el tiempo restante.

    private bool quiereAtacar = false; // Bandera para capturar la pulsación del ataque.
    public Sprite spriteAtacando; //variable pública para el sprite de ataque

    // Componente necesario para los cambios de sprite
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Opcional: Límite de Caída para Muerte
    public float limiteYDeCaida = -10f; 

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        // 1. Captura de Entrada
        entradaHorizontal = Input.GetAxisRaw("Horizontal"); 

        if (Input.GetButtonDown("Jump"))
        {
            quiereSaltar = true;
        }

        if (Input.GetKeyDown(KeyCode.K) && !estaAtacando)
        {
            quiereAtacar = true;
        }

        ControlarSprites();

        // Lógica de Muerte por Caída (Llama al script PlayerHealth)
        if (transform.position.y < limiteYDeCaida)
        {
            // Buscamos el script PlayerHealth en el mismo objeto y llamamos a Morir()
            GetComponent<PlayerHealth>()?.Morir(); 
        }
    }

    private void FixedUpdate()
    {
        // 1. Movimiento Horizontal
        rb2D.linearVelocity = new Vector2(entradaHorizontal * velocidad, rb2D.linearVelocity.y);
        
        // 2. Salto
        if (quiereSaltar && EstaEnElSuelo())
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, fuerzaSalto);
            quiereSaltar = false;
        }

        // 3. Giro
        if (entradaHorizontal != 0)
        {
            if ((entradaHorizontal < 0 && MirandoALaDerecha()) || (entradaHorizontal > 0 && !MirandoALaDerecha()))
            {
                Girar();
            }
        }

        // 1. Ejecutar Ataque y Configurar Temporizador
        if (quiereAtacar)
        {
            Atacar();
            quiereAtacar = false;

            // INICIO DEL TEMPORIZADOR DE ATAQUE
            estaAtacando = true;
            tiempoRestanteAtaque = duracionAtaque;
        }

        // 2. Manejar Temporizador de Ataque
        if (estaAtacando)
        {
            tiempoRestanteAtaque -= Time.fixedDeltaTime;

            if (tiempoRestanteAtaque <= 0)
            {
                // FIN DEL TEMPORIZADOR
                estaAtacando = false;
            }
        }
    }

    // Funciones de Soporte

    private void ControlarSprites()
    {
        // Usaremos la entrada horizontal (si el jugador está presionando una tecla) 
        // y la detección de suelo/aire.

        bool estaEnElAire = !EstaEnElSuelo() || Mathf.Abs(rb2D.linearVelocity.y) > 0.01f;

        if (estaAtacando) // Usa la nueva variable booleana que se controla con el temporizador
        {
            spriteRenderer.sprite = spriteAtacando;
            return;
        }

        if (estaEnElAire)
        {
            // Prioridad 1: Siempre mostrar el sprite de salto si está en el aire.
            spriteRenderer.sprite = spriteSaltando;
        }
        else
        {
            // Prioridad 2: Si está en el suelo.

            // El jugador se está moviendo (usamos entradaHorizontal para una respuesta instantánea al presionar la tecla)
            if (entradaHorizontal != 0)
            {
                spriteRenderer.sprite = spriteCorriendo;
            }
            else
            {
                // El jugador está quieto
                spriteRenderer.sprite = spriteIdle;
            }
        }
    }

    private void Atacar()
    {
        // 1. Detección de Colisión
        Collider2D[] objetosGolpeados = Physics2D.OverlapCircleAll(puntoAtaque.position, radioAtaque, capaEnemigo);

        foreach (Collider2D objeto in objetosGolpeados)
        {
            // Intentamos obtener la INTERFAZ IDamagable.
            IDamagable atacable = objeto.GetComponent<IDamagable>();

            if (atacable != null)
            {
                // Si el objeto implementa IDamagable (es decir, puede recibir daño), lo atacamos.
                // El objeto atacable (Caja, Enemigo, etc.) se encargará de gestionar el daño internamente.
                atacable.RecibirDano(1); // Daño de 1 por golpe

                // Si solo queremos golpear a un objeto por ataque, podemos salir del bucle:
                // break;
            }
        }
    }

    // Opcional: Para ver visualmente dónde está el círculo de ataque en el editor.
    private void OnDrawGizmosSelected()
    {
        if (puntoAtaque == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(puntoAtaque.position, radioAtaque);
    }

    private bool EstaEnElSuelo()
    {
        return Physics2D.OverlapCircle(chequeadorSuelo.position, radioChequeo, capaSuelo);
    }
    
    private void Girar()
    {
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }

    private bool MirandoALaDerecha()
    {
        return transform.localScale.x > 0;
    }
}