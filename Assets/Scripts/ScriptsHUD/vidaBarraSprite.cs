using UnityEngine;
using UnityEngine.UI;

public class BarraVidaSprite : MonoBehaviour
{
    // ASIGNAR EN EL INSPECTOR (5 Sprites: 0=Vacía, 4=Llena)
    public Sprite[] estadosSprites;
    public Animator barraAnimator;

    // Constantes para el Animator
    private const string ANIM_TRIGGER = "RecibirDano";

    private Image _barraImage;
    // La Vida Máxima se define por el índice más alto del array (4)
    public const int VIDA_MAXIMA = 4;

    void Awake()
    {
        _barraImage = GetComponent<Image>();

        // La validación debe ser 5 elementos.
        if (estadosSprites == null || estadosSprites.Length != 5)
        {
            Debug.LogError("El array de estadosSprites debe tener exactamente 5 elementos (índices 0 a 4).");
        }
    }

    /// <summary>
    /// Actualiza el HUD de vida mostrando el sprite correspondiente.
    /// </summary>
    /// <param name="vidaRestante">La cantidad de puntos de vida restantes (0 a 4).</param>
    public void ActualizarEstado(int vidaRestante)
    {
        // El índice del sprite es igual a los puntos de vida restantes.
        int indiceSprite = Mathf.Clamp(vidaRestante, 0, VIDA_MAXIMA);

        // Solo reproducimos la animación si hubo una pérdida de vida
        if (indiceSprite < GetIndiceActual())
        {
            ReproducirAnimacion();
        }

        // Cambia el sprite
        if (_barraImage != null && indiceSprite < estadosSprites.Length)
        {
            _barraImage.sprite = estadosSprites[indiceSprite];
        }
    }

    // Devuelve el índice actual del sprite que está visible
    private int GetIndiceActual()
    {
        // Si el sprite actual es uno de los estados, devuelve su índice.
        for (int i = 0; i <= VIDA_MAXIMA; i++)
        {
            if (_barraImage.sprite == estadosSprites[i])
            {
                return i;
            }
        }
        return VIDA_MAXIMA; // Asume que es Full si no se encuentra
    }

    private void ReproducirAnimacion()
    {
        if (barraAnimator != null)
        {
            barraAnimator.SetTrigger(ANIM_TRIGGER);
        }
    }
}