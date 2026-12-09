using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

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

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        PlayerPrefs.Save();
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