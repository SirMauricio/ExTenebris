using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EscudoVisual : MonoBehaviour
{
    // ASIGNAR EN EL INSPECTOR (3 Sprites en orden: 3s, 2s, 1s)
    public Sprite[] estadosEscudo;

    private Image _shieldImage;

    // Índices de los sprites en el array
    private const int SPRITE_3_SECONDS = 0;
    private const int SPRITE_2_SECONDS = 1;
    private const int SPRITE_1_SECOND = 2;

    void Awake()
    {
        _shieldImage = GetComponent<Image>();
        // Aseguramos que la imagen esté deshabilitada al iniciar
        _shieldImage.enabled = false;
    }

    /// <summary>
    /// Activa el escudo visual y comienza la cuenta regresiva.
    /// </summary>
    public void ActivarEscudo(float duracion)
    {
        // Detiene cualquier corrutina de escudo previa para evitar conflictos
        StopAllCoroutines();

        _shieldImage.enabled = true;

        // Inicia la corrutina que gestiona el tiempo y los sprites
        StartCoroutine(GestionarEscudo(duracion));
    }

    private IEnumerator GestionarEscudo(float duracion)
    {
        // 1. Estado Inicial: 3 segundos restantes
        CambiarSprite(SPRITE_3_SECONDS);

        // Esperar hasta que queden exactamente 2.0 segundos o menos
        // (3.0s de duración - 2.0s = esperar 1.0s)
        yield return new WaitForSeconds(duracion - 2.0f);

        // 2. Estado Intermedio: 2 segundos restantes
        CambiarSprite(SPRITE_2_SECONDS);
        yield return new WaitForSeconds(1.0f); // Esperar 1 segundo más

        // 3. Estado Final: 1 segundo restante
        CambiarSprite(SPRITE_1_SECOND);
        yield return new WaitForSeconds(1.0f); // Esperar el último segundo

        // 4. Final del Escudo
        DesactivarEscudo();
    }

    private void CambiarSprite(int index)
    {
        if (estadosEscudo != null && index >= 0 && index < estadosEscudo.Length)
        {
            _shieldImage.sprite = estadosEscudo[index];
        }
    }

    public void DesactivarEscudo()
    {
        _shieldImage.enabled = false;
        // Aquí puedes añadir una lógica de "desvanecimiento" o animación de fin de escudo
    }
}
