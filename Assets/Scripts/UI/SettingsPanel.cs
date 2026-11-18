using UnityEngine;
using UnityEngine.UI;

//This script controls the settings panel which currently only handles the music & sfx volume
//These are saved through PlayerPrefs rather than being part of the save file itself
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void OnEnable()
    {
        if (AudioManager.Instance == null) return;
        //Starts to volume at 0.75 instead of 1 initially so nothing is overly loud right out the gate.
        //(Kind of a personal preference thing cause I hate when games blast the music and sound at you when you first open it)
        musicSlider.value = PlayerPrefs.GetFloat("MusicVol", 0.75f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVol", 0.75f);

        AudioManager.Instance.SetMusicVolume(musicSlider.value);
        AudioManager.Instance.SetSFXVolume(sfxSlider.value);
    }

    public void OnMusicSliderChanged(float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
        PlayerPrefs.SetFloat("MusicVol", value);
    }

    public void OnSFXSliderChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
        PlayerPrefs.SetFloat("SFXVol", value);
    }
}
