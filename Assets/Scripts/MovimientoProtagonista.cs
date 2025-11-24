using UnityEngine;

public class MovimientoProtagonista : MonoBehaviour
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

    [Header("Animación")]
    [SerializeField] private Animator anim;
    private const string ANIM_SPEED_PARAM = "Speed"; // Usamos el mismo nombre del Animator
    private const string ANIM_ATTACK_PARAM = "Atacar"; // Usaremos un Trigger para el ataque

    [Header("Retardo Animación")]
    // Tiempo que la animación de correr se mantiene activa tras soltar la tecla
    public float tiempoRetardoIdle = 1f;
    private float _contadorRetardoIdle;

    // Componente necesario para los cambios de sprite
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Opcional: Límite de Caída para Muerte
    public float limiteYDeCaida = -10f;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        if (anim == null)
            Debug.LogError("Falta el componente Animator en el Protagonista.");
    }

    void Update()
    {
        // 1. Captura de Entrada
        entradaHorizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            quiereSaltar = true;
        }

        if (Input.GetKeyDown(KeyCode.K) && !estaAtacando)
        {
            quiereAtacar = true;
        }

        ControlarAnimaciones();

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

            // DISPARAR EL TRIGGER DE ANIMACIÓN
            if (anim != null)
            {
                anim.SetTrigger(ANIM_ATTACK_PARAM);
            }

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

    private void ControlarAnimaciones()
    {
        if (anim == null) return;

        // La velocidad de input es el valor absoluto de la entrada horizontal
        float velocidadInput = Mathf.Abs(entradaHorizontal);

        if (velocidadInput > 0.01f)
        {
            // 1. HAY MOVIMIENTO:
            // Reseteamos el contador y establecemos Speed a un valor alto (ej. 1.0) 
            // para que la transición de Correr se active.
            _contadorRetardoIdle = tiempoRetardoIdle;
            anim.SetFloat(ANIM_SPEED_PARAM, 1.0f);
        }
        else // El personaje ha soltado la tecla (velocidadInput es ~ 0)
        {
            if (_contadorRetardoIdle > 0)
            {
                // 2. RETARDO ACTIVO:
                // Descontamos tiempo. MANTENEMOS la animación de Correr activa
                // enviando una velocidad > 0.1 al Animator.
                _contadorRetardoIdle -= Time.deltaTime;

                // Mantenemos la velocidad artificialmente por encima del umbral de 0.1
                // para evitar que el Animator regrese a Idle.
                anim.SetFloat(ANIM_SPEED_PARAM, 0.2f);
            }
            else
            {
                // 3. RETARDO EXPIRADO:
                // El tiempo ha terminado. La velocidad debe ser 0 para activar 
                // la transición Correr -> Idle.
                anim.SetFloat(ANIM_SPEED_PARAM, 0f);
            }
        }

        // (Lógica de salto o ataque puede ir aquí, si afecta las animaciones)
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