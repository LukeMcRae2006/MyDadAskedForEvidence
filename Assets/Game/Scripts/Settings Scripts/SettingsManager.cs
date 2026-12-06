using UnityEngine;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown graphicsQualityDropdown;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterVolumeSlider, jumpscareVolumeSlider;
    [SerializeField] private InputActionReference pauseInput;
    
    [SerializeField] private GameObject pauseMenuUI;
    public static SettingsManager Instance;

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

    }
   

   void TogglePauseMenu()
    {
        // Implement your pause menu toggle logic here
        pauseMenuUI.SetActive(!pauseMenuUI.activeSelf);
        IsPaused = pauseMenuUI.activeSelf;

        if(IsPaused == false)
        {
            //if paused == false then just set curosr to locked and invisible so player doesnt have to re click the game to play
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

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
