using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; // ¡Nuevo! Necesario para la navegación con teclado.
using UnityEngine.UI;         // ¡Nuevo! Necesario para referenciar botones.

public class VideoSequenceManager : MonoBehaviour
{
    // === VÍDEOS ===
    public VideoPlayer videoPlayer;
    public VideoClip logoClip;          // 1. Logo Desarrolladora
    public VideoClip introClip;         // 2. Intro al Título del Juego
    public VideoClip animationMenuLoop; // ¡NUEVO! 3. Video de Fondo en Loop

    // === INTERFAZ DE USUARIO ===
    [Header("Elementos Interactivos")]
    public GameObject interactiveMenuPanel; // Contenedor de botones (desactivado al inicio)
    public Button firstSelectedButton;      // Botón que se enfoca al iniciar el menú

    private int currentStep = 0; // 0: Logo, 1: Intro, 2: Finalizado
    private const string GameSceneName = "GameLevel"; // Nombre de tu escena del primer nivel

    void Start()
    {
        // Al iniciar, el panel interactivo debe estar oculto
        if (interactiveMenuPanel != null)
        {
            interactiveMenuPanel.SetActive(false);
        }

        videoPlayer.loopPointReached += OnVideoFinished;
        StartNextClip();
    }

    // --- LÓGICA DE SECUENCIA DE CLIPS ---
    void StartNextClip()
    {
        if (currentStep == 0)
        {
            // PASO 1: Reproducir Logo
            videoPlayer.clip = logoClip;
            currentStep = 1;
        }
        else if (currentStep == 1)
        {
            // PASO 2: Reproducir Intro al Título
            videoPlayer.clip = introClip;
            currentStep = 2;
        }
        else // currentStep == 2 (Secuencia terminada)
        {
            // PASO 3: Transición al menú interactivo
            SetupInteractiveMenu();
            return;
        }

        videoPlayer.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        // Esta función se llama automáticamente al finalizar cada clip
        StartNextClip();
    }

    void SetupInteractiveMenu()
    {
        Debug.Log("Activando Menú Interactivo.");

        // 1. Cargar el Video de Fondo en Loop
        videoPlayer.clip = animationMenuLoop;
        videoPlayer.isLooping = true; // ¡Importante para que no se detenga!
        videoPlayer.Play();

        // 2. Mostrar los Botones
        if (interactiveMenuPanel != null)
        {
            interactiveMenuPanel.SetActive(true);
        }

        // 3. Establecer el Primer Botón Seleccionado (para navegación con teclado/gamepad)
        if (firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton.gameObject);
        }
    }

    // --- FUNCIONALIDAD DE BOTONES ---
    // (Asignar estas funciones a los eventos On Click() de tus botones)

    public void StartGame()
    {
        // Asegúrate de que "GameLevel" esté en Build Settings
        SceneManager.LoadScene(GameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // Opcional: Permitir al jugador saltar la introducción
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
        {
            videoPlayer.Stop();
            SetupInteractiveMenu();
        }
    }
}