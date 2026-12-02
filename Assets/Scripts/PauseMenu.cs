/**
Manages the game's pause menu, including pausing and resuming
gameplay, adjusting mouse sensitivity, and returning to the main menu.
Controls cursor visibility and game time while saving sensitivity
preferences between gameplay sessions using PlayerPrefs.
**/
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
    [SerializeField] private float defaultSensitivity = 0.2f; 

    // gives shared access to pause state and mous sensitivity
    public static bool IsPaused { get; private set; }
    public static float MouseSensitivity { get; private set; }

    private void Awake()
    {
        // Load saved sensitivity (or fall back to default) before any player script reads it
        MouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", defaultSensitivity);
    }

    private void Start()
    {
        // initalizes sensitvity slider and register a listener to change 
        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = MouseSensitivity;
            sensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
        }

        Resume();
    }

    private void Update()
    {
        // detects esc or p key to open pause menu
        if (Keyboard.current != null &&
           (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
        {
            if (IsPaused)
                Resume();
            else
                Pause();
        }
    }

    // updates mouse sensitity and stores preferences for future gameplay
    public void SetMouseSensitivity(float value)
    {
        MouseSensitivity = value;
        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }

    public void Pause()
    {
        // opens pause UI and stops timescale
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        IsPaused = true;

        // display cursor for screen
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void Resume()
    {
        // removes pause UI and sets timescale
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;

        // Re-lock cursor for FPS / 3D camera games
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // saves preferences and loads menu screen
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        PlayerPrefs.Save();
        SceneManager.LoadScene(mainMenuSceneName);
    }
}