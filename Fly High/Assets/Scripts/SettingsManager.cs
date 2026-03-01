using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Toggle fullscreenToggle;
    public TMP_Dropdown resolutionDropdown;
    public GameObject settingsPanel;

    void Start()
    {
        // Load saved settings or set defaults
        fullscreenToggle.isOn = Screen.fullScreen;
        PopulateResolutions();
    }

    public void SetMasterVolume(float value)
    {
        // Hook into AudioMixer later
        Debug.Log("Master Volume: " + value);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void SetResolution(int index)
    {
        Resolution res = Screen.resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    void PopulateResolutions()
    {
        resolutionDropdown.ClearOptions();
        var options = new List<string>();
        foreach (Resolution res in Screen.resolutions)
            options.Add(res.width + " x " + res.height);
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = options.Count - 1;
        resolutionDropdown.RefreshShownValue();
    }
}