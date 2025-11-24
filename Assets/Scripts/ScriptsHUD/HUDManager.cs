using UnityEngine;
using TMPro; // Necesario para TextMeshPro
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    // ===================================================================
    //                  PUNTUACIÓN (SCORE)
    // ===================================================================

    [Header("Puntuación")]
    public TextMeshProUGUI puntosMarcador;
    public Animator puntosAnimator;

    private int _puntuacionActual = 0;
    private const string ANIM_TRIGGER_PUNTOS = "ObtenerPuntos"; // Renombrado para claridad

    // ===================================================================
    //                  VIDA (HP)
    // ===================================================================

    [Header("Vida Discreta")]
    public BarraVidaSprite vidaBarraSprite;

    // AÑADIR ESTA NUEVA REFERENCIA:
    public VitalesBarraSprite vitalesBarraSecundaria;

    private const int VIDA_MAXIMA = 4;
    private int _vidaActual = VIDA_MAXIMA;

    // ===================================================================
    //                  MANÁ (MP)
    // ===================================================================

    [Header("Maná Discreto")]
    // Referencia al script que controla la barra de maná por sprites (BarraManaSprite.cs)
    public BarraManaSprite manaBarraSprite;

    // El valor numérico máximo de maná debe coincidir con el del script BarraManaSprite.cs
    private const int MANA_MAXIMO_VALOR = 400;

    // ===================================================================
    //                  MÉTODOS INICIALES
    // ===================================================================

    void Start()
    {
        // Inicializa la puntuación
        ActualizarMarcador(0);

        // Inicializa la vida al máximo
        if (vidaBarraSprite != null)
        {
            vidaBarraSprite.ActualizarEstado(_vidaActual);
        }

        // El maná se inicializa automáticamente en BarraManaSprite.cs
    }

    // ===================================================================
    //                  MÉTODOS DE VIDA
    // ===================================================================

    /// <summary>
    /// Reduce la vida en 1 (recibe un golpe) y actualiza los sprites.
    /// </summary>
    public void RecibirGolpe()
    {
        if (vidaBarraSprite == null) return;

        _vidaActual = Mathf.Max(_vidaActual - 1, 0);

        // 1. Actualiza la barra principal
        vidaBarraSprite.ActualizarEstado(_vidaActual);

        // 2. LLAMA A LA BARRA SECUNDARIA
        if (vitalesBarraSecundaria != null)
        {
            vitalesBarraSecundaria.ActualizarEstado(_vidaActual);
        }

        if (_vidaActual == 0)
        {
            Debug.Log("¡Personaje Derrotado!");
        }
    }

    /// <summary>
    /// Cura la vida en una cantidad y actualiza los sprites.
    /// </summary>
    public void CurarGolpe(int cantidad)
    {
        if (vidaBarraSprite == null) return;

        _vidaActual = Mathf.Min(_vidaActual + cantidad, VIDA_MAXIMA);

        // 1. Actualiza la barra principal
        vidaBarraSprite.ActualizarEstado(_vidaActual);

        // 2. LLAMA A LA BARRA SECUNDARIA
        if (vitalesBarraSecundaria != null)
        {
            vitalesBarraSecundaria.ActualizarEstado(_vidaActual);
        }
    }

    // ===================================================================
    //                  MÉTODOS DE MANÁ
    // ===================================================================

    /// <summary>
    /// Intenta gastar Maná. Devuelve 'true' si el gasto es exitoso.
    /// Se recomienda que las Habilidades llamen directamente a esta función 
    /// en el script BarraManaSprite.
    /// </summary>
    public bool IntentarGastarMana(int costo)
    {
        if (manaBarraSprite == null) return false;

        // La lógica de gasto, animación y cambio de sprite está en BarraManaSprite.cs
        return manaBarraSprite.IntentarGastarMana(costo);
    }

    /// <summary>
    /// Recupera Maná en una cantidad.
    /// </summary>
    public void RecuperarMana(int cantidad)
    {
        if (manaBarraSprite == null) return;

        manaBarraSprite.RecuperarMana(cantidad);
    }

    // ===================================================================
    //                  MÉTODOS DE PUNTUACIÓN
    // ===================================================================

    /// <summary>
    /// Suma puntos a la puntuación actual.
    /// </summary>
    public void SumarPuntos(int cantidad)
    {
        _puntuacionActual += cantidad;
        ActualizarMarcador(_puntuacionActual);
        ReproducirAnimacionPuntos();
    }

    private void ActualizarMarcador(int nuevaPuntuacion)
    {
        if (puntosMarcador != null)
        {
            puntosMarcador.text = nuevaPuntuacion.ToString();
        }
    }

    private void ReproducirAnimacionPuntos()
    {
        if (puntosAnimator != null)
        {
            // Dispara la animación del ícono de puntos
            puntosAnimator.SetTrigger(ANIM_TRIGGER_PUNTOS);
        }
    }
}