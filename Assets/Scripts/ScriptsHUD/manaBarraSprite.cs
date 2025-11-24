using UnityEngine;
using UnityEngine.UI;

public class BarraManaSprite : MonoBehaviour
{
    // ASIGNAR EN EL INSPECTOR (5 Sprites: 0=Vacía, 4=Llena)
    public Sprite[] estadosSprites;
    public Animator barraAnimator;

    // 400 es el valor máximo numérico
    private const int MANA_MAXIMO_VALOR = 400;

    // Umbrales para 5 estados (400 / 4 secciones = 100 por sección)
    // 4: [301 - 400], 3: [201 - 300], 2: [101 - 200], 1: [1 - 100], 0: [0]
    // Usamos 301, 201, 101, 1 como umbrales inferiores.
    public readonly int[] umbralesMana = { 301, 201, 101, 1 };

    private Image _barraImage;
    private int _manaActual = MANA_MAXIMO_VALOR;

    private const string ANIM_TRIGGER_GASTO = "GastarMana";
    private const string ANIM_TRIGGER_RECUPERAR = "RecuperarMana";

    public int ManaActual => _manaActual;

    void Awake()
    {
        _barraImage = GetComponent<Image>();

        if (estadosSprites == null || estadosSprites.Length != 5)
        {
            Debug.LogError("El array de estadosSprites debe tener exactamente 5 elementos (índices 0 a 4).");
        }
        ActualizarSpriteVisual(); // Inicializa el sprite al estado lleno
    }

    /// <summary>
    /// Intenta gastar Maná. Devuelve 'true' si el gasto es exitoso.
    /// </summary>
    public bool IntentarGastarMana(int costo)
    {
        if (_manaActual >= costo)
        {
            int manaAnterior = _manaActual;
            _manaActual -= costo;

            // Si el nuevo valor cae en un umbral visual menor, reproducimos la animación
            if (ObtenerIndiceSprite(manaAnterior) > ObtenerIndiceSprite(_manaActual))
            {
                ReproducirAnimacion(ANIM_TRIGGER_GASTO);
            }

            ActualizarSpriteVisual();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Recupera Maná sin exceder el máximo.
    /// </summary>
    public void RecuperarMana(int cantidad)
    {
        int manaAnterior = _manaActual;
        _manaActual = Mathf.Min(_manaActual + cantidad, MANA_MAXIMO_VALOR);

        if (ObtenerIndiceSprite(manaAnterior) < ObtenerIndiceSprite(_manaActual))
        {
            ReproducirAnimacion(ANIM_TRIGGER_RECUPERAR);
        }
        ActualizarSpriteVisual();
    }

    private void ActualizarSpriteVisual()
    {
        int indiceSprite = ObtenerIndiceSprite(_manaActual);

        // Asigna el sprite
        if (_barraImage != null && indiceSprite < estadosSprites.Length)
        {
            _barraImage.sprite = estadosSprites[indiceSprite];
        }
    }

    // Método auxiliar para determinar el índice del sprite basado en el valor de maná
    private int ObtenerIndiceSprite(int valorMana)
    {
        // El valor 400 corresponde al índice 4 (el último sprite)
        if (valorMana >= umbralesMana[0]) return 4;

        // 301 - 400 (corresponde al índice 3)
        if (valorMana >= umbralesMana[1]) return 3;

        // 201 - 300 (corresponde al índice 2)
        if (valorMana >= umbralesMana[2]) return 2;

        // 101 - 200 (corresponde al índice 1)
        if (valorMana >= umbralesMana[3]) return 1;

        // 0 (corresponde al índice 0)
        return 0;
    }

    private void ReproducirAnimacion(string trigger)
    {
        if (barraAnimator != null)
        {
            barraAnimator.SetTrigger(trigger);
        }
    }
}
