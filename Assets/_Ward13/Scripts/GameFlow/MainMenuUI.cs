using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class MainMenuUI : MonoBehaviour
{
    public GameObject settingsPanel;

    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider brightnessSlider;
    public Slider mouseSensitivitySlider;

    public AudioMixer audioMixer;

    private void Start()
    {
        float savedMaster = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float savedMusic = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        float savedBrightness = PlayerPrefs.GetFloat("Brightness", 0.5f);
        float savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 0.5f);

        masterVolumeSlider.SetValueWithoutNotify(savedMaster);
        musicVolumeSlider.SetValueWithoutNotify(savedMusic);
        sfxVolumeSlider.SetValueWithoutNotify(savedSFX);
        brightnessSlider.SetValueWithoutNotify(savedBrightness);
        mouseSensitivitySlider.SetValueWithoutNotify(savedSensitivity);

        SetMasterVolume(savedMaster);
        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);
        SetBrightness(savedBrightness);
        SetMouseSensitivity(savedSensitivity);
    }

    private void Update()
    {
        // Esc goes one step back: controls page -> settings -> menu
        if (!settingsPanel.activeSelf || Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        Transform controls = settingsPanel.transform.Find("KeyboardControlsPanel");
        if (controls && controls.gameObject.activeSelf) controls.gameObject.SetActive(false);
        else CloseSettings();
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
        ShowMenuButtons(false);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        ShowMenuButtons(true);
        PlayerPrefs.Save();
    }

    /// <summary>The buttons behind the settings page could still be clicked, so they are hidden meanwhile.</summary>
    private void ShowMenuButtons(bool show)
    {
        foreach (string button in new[] { "NewGameButton", "SettingsButton", "QuitButton" })
            settingsPanel.transform.parent.Find(button).gameObject.SetActive(show);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("MusicVolume", ConvertToDecibels(volume));
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume", ConvertToDecibels(volume));
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void SetBrightness(float brightness)
    {
        PlayerPrefs.SetFloat("Brightness", Mathf.Clamp01(brightness));
    }

    public void SetMouseSensitivity(float sensitivity)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", Mathf.Clamp01(sensitivity));
    }

    private float ConvertToDecibels(float volume)
    {
        return Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
    }
}