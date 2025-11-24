using UnityEngine;
using UnityEngine.UI;

public class VitalesBarraSprite : MonoBehaviour
{
    // ASIGNAR EN EL INSPECTOR (5 Sprites: 0=Vacía, 4=Llena)
    public Sprite[] estadosSprites;
    public Animator barraAnimator; // Opcional: para un efecto de animación diferente

    // La constante de vida máxima se toma de la barra principal (4 puntos de golpe)
    public const int VIDA_MAXIMA = 4;

    // Constante para el Animator (puedes usar el mismo o uno nuevo)
    private const string ANIM_TRIGGER = "RecibirDano";

    private Image _barraImage;

    void Awake()
    {
        _barraImage = GetComponent<Image>();

        if (estadosSprites == null || estadosSprites.Length != 5)
        {
            Debug.LogError("VitalesBarraSprite: El array de estadosSprites debe tener exactamente 5 elementos (índices 0 a 4).");
        }
    }

    /// <summary>
    /// Actualiza el HUD visual secundario con la vida restante.
    /// </summary>
    /// <param name="vidaRestante">La cantidad de puntos de vida restantes (0 a 4).</param>
    public void ActualizarEstado(int vidaRestante)
    {
        // El índice del sprite es igual a los puntos de vida restantes.
        int indiceSprite = Mathf.Clamp(vidaRestante, 0, VIDA_MAXIMA);

        // La lógica de animación se dispara si la vida baja o sube
        if (indiceSprite < GetIndiceActual())
        {
            // Daño
            ReproducirAnimacion();
        }
        // Nota: Puedes agregar lógica para una animación de curación si creas un trigger separado.

        // Cambia el sprite
        if (_barraImage != null && indiceSprite < estadosSprites.Length)
        {
            _barraImage.sprite = estadosSprites[indiceSprite];
        }
    }

    // Devuelve el índice actual del sprite que está visible
    private int GetIndiceActual()
    {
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