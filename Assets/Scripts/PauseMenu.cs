using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//AI CODE Generated but reviewed and understood
public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private Slider sensitivitySlider;

    [Header("Scene & Sensitivity Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private float defaultSensitivity = 0.2f; // Good baseline for New Input System mouse delta

    public static bool IsPaused { get; private set; }
    public static float MouseSensitivity { get; private set; }

    private void Awake()
    {
        // Load saved sensitivity (or fall back to default) before any player script reads it
        MouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", defaultSensitivity);
    }

    private void Start()
    {
        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = MouseSensitivity;
            sensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
        }

        Resume();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
           (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
        {
            if (IsPaused)
                Resume();
            else
                Pause();
        }
    }

    public void SetMouseSensitivity(float value)
    {
        MouseSensitivity = value;
        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        IsPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;

        // Re-lock cursor for FPS / 3D camera games
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        PlayerPrefs.Save();
        SceneManager.LoadScene(mainMenuSceneName);
    }
}