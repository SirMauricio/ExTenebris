using UnityEngine;

public class PactoDeNoAgresion : MonoBehaviour
{
    // ASIGNAR EN EL INSPECTOR
    public HUDManager hudManager;
    public EscudoVisual escudoVisual; // La referencia a tu imagen de escudo en el Canvas

    private const int COSTO_MANA = 200; // El costo de 2 estados de maná (de 400 máx)
    private const float DURACION_ESCUDO = 3.0f;

    // Variable para prevenir que se lance el escudo si ya está activo
    private bool _escudoActivo = false;

    void Start()
    {
        // Intentar encontrar las referencias si no se asignaron en el Inspector
        if (hudManager == null)
            hudManager = FindObjectOfType<HUDManager>();
    }

    /// <summary>
    /// Método principal para intentar lanzar la habilidad.
    /// </summary>
    public void LanzarPacto()
    {
        if (_escudoActivo)
        {
            Debug.Log("Error: El Pacto de No Agresión ya está activo.");
            return;
        }

        if (hudManager != null && escudoVisual != null)
        {
            // 1. Intentar gastar 200 de maná a través del HUDManager
            bool gastoExitoso = hudManager.IntentarGastarMana(COSTO_MANA);

            if (gastoExitoso)
            {
                Debug.Log("Pacto de No Agresión: Lanzado con éxito.");

                // 2. Marcar como activo, activar el visual y la duración
                _escudoActivo = true;
                escudoVisual.ActivarEscudo(DURACION_ESCUDO);

                // 3. Programar la desactivación del estado de la habilidad interna
                Invoke("DesactivarHabilidad", DURACION_ESCUDO);

                // (Opcional) Aquí se integraría la lógica de invulnerabilidad del personaje
                // Ejemplo: GetComponent<PlayerStats>().SetInvulnerable(true, DURACION_ESCUDO);
            }
            else
            {
                Debug.Log("Maná insuficiente para el Pacto de No Agresión (Costo: 200).");
            }
        }
        else
        {
            Debug.LogError("Faltan referencias: Asigna HUDManager y EscudoVisual en el Inspector.");
        }
    }

    private void DesactivarHabilidad()
    {
        _escudoActivo = false;
        Debug.Log("Pacto de No Agresión: Finalizado.");
    }

    // Ejemplo de entrada de jugador para probar (puedes cambiar KeyCode.Q por tu botón)
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            LanzarPacto();
        }
    }
}