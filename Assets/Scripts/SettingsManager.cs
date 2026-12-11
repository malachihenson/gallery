using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public class SettingsManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsObject;
    [SerializeField] private MenuManager mm;
    [SerializeField] private Toggle[] toggles;
    [SerializeField] private Slider[] sliders;
    [SerializeField] private TextMeshProUGUI[] sliderLabels;
    void Start()
    {
        settingsObject.SetActive(false);
    }
    void Update()
    {
        
    }
    public void UpdateValue(int id)
    {
        switch(id)
        {
            case 0:
                mm.currentSave.fullScreen = toggles[0].isOn;
                Screen.fullScreen = toggles[0].isOn;
                break;
            case 1:
                mm.currentSave.vSync = toggles[1].isOn;
                if(toggles[1].isOn)
                {
                    QualitySettings.vSyncCount = 2;
                } else
                {
                    QualitySettings.vSyncCount = 0;
                }
                break;
            case 2:
                mm.currentSave.masterVolume = sliders[0].value;
                sliderLabels[0].text = Math.Floor(sliders[0].value * 100).ToString();
                mm.musicSource.volume = mm.currentSave.musicVolume * sliders[0].value;
                mm.sfxSource.volume = mm.currentSave.sfxVolume * sliders[0].value;
                break;
            case 3:
                mm.currentSave.musicVolume = sliders[1].value;
                sliderLabels[1].text = Math.Floor(sliders[1].value * 100).ToString();
                mm.musicSource.volume = sliders[1].value * mm.currentSave.masterVolume;
                break;
            case 4:
                mm.currentSave.sfxVolume = sliders[2].value;
                sliderLabels[2].text = Math.Floor(sliders[2].value * 100).ToString();
                mm.sfxSource.volume = sliders[2].value * mm.currentSave.masterVolume;
                break;
        }
    }
    public void OpenSettings()
    {
        settingsObject.SetActive(true);
        toggles[0].isOn = mm.currentSave.fullScreen;
        toggles[1].isOn = mm.currentSave.vSync;
        sliders[0].value = mm.currentSave.masterVolume;
        sliderLabels[0].text = Math.Floor(mm.currentSave.masterVolume * 100).ToString();
        sliders[1].value = mm.currentSave.musicVolume;
        sliderLabels[1].text = Math.Floor(mm.currentSave.musicVolume * 100).ToString();
        sliders[2].value = mm.currentSave.sfxVolume;
        sliderLabels[2].text = Math.Floor(mm.currentSave.sfxVolume * 100).ToString();
    }
    public void SaveSettings()
    {
        mm.SaveSettings();
        StartCoroutine(mm.Transition(18));
    }
}
