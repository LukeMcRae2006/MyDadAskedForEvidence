using UnityEngine;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown graphicsQualityDropdown;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterVolumeSlider, jumpscareVolumeSlider;
    [SerializeField] private InputActionReference pauseInput;
    
    [SerializeField] private GameObject pauseMenuUI;
    public static SettingsManager Instance;
    [SerializeField] private GameObject returnToMainMenuButton;

    public bool IsPaused { get; private set; } = false;
  
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
   void Update()
    {
        if(pauseInput.action.triggered)
        {
           
            TogglePauseMenu();
        }

        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "MainMenu")
        {
            //if the scene is not main menu then set the return to main menu button to active
            returnToMainMenuButton.SetActive(true);
        }
        else
        {
            returnToMainMenuButton.SetActive(false);
            //set cursor to visible since we are on the main menu scene
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

    }
   

   void TogglePauseMenu()
    {
        // Implement your pause menu toggle logic here
        pauseMenuUI.SetActive(!pauseMenuUI.activeSelf);
        IsPaused = pauseMenuUI.activeSelf;

        if(IsPaused == false && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "MainMenu")
        {
            //if paused == false then just set curosr to locked and invisible so player doesnt have to re click the game to play
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }

    public void QuitApplication()
    {
        Application.Quit();
    }

    public void ReturnToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    public void ToggleFullscreen(bool isFullscreen)
    {
        
        Screen.fullScreen = isFullscreen;
    }

    public void ChangeMasterVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", volume);
    }   

    public void ChangeJumpscareVolume(float volume)
    {
        audioMixer.SetFloat("JumpscareVolume", volume);
    }

    public void OnGraphicsQualityChanged()
    {
        QualitySettings.SetQualityLevel(graphicsQualityDropdown.value);
    }


}
