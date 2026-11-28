using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

//This script is used to manage the audio and split the music and sfx audio into their own things
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip buttonClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;
    private const string MusicParam = "MusicVol";
    private const string SFXParam = "SFXVol";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        StartCoroutine(ApplySavedVolume());
    }

    //Needed to be done this way so it waits a frame before applying the users saved prefs because otherwise they get overwritten
    private IEnumerator ApplySavedVolume()
    {
        yield return null;
        SetMusicVolume(PlayerPrefs.GetFloat("MusicVol", 0.75f));
        SetSFXVolume(PlayerPrefs.GetFloat("SFXVol", 0.75f));
    }

    public void PlayMusic(AudioClip clip, float clipVolume)
    {
        if (musicSource == null || clip == null) return;
        musicSource.volume = Mathf.Clamp01(clipVolume);
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void ButtonSFX()
    {
        if (sfxSource == null || buttonClip == null) return;
        sfxSource.PlayOneShot(buttonClip);
    }

    public void WinSFX()
    {
        if (sfxSource == null || winClip == null) return;
        sfxSource.PlayOneShot(winClip);
    }

    public void LoseSFX()
    {
        if (sfxSource == null || loseClip == null) return;
        sfxSource.PlayOneShot(loseClip);
    }

    public void SetMusicVolume(float volume01)
    {
        //This converts the slider value to decibels since that is what the audioMixer uses
        float dB = volume01 > 0.0001f ? Mathf.Log10(volume01) * 20f : -80f;
        audioMixer.SetFloat(MusicParam, dB);
    }

    public void SetSFXVolume (float volume01)
    {
        float dB = volume01 > 0.0001f ? Mathf.Log10(volume01) * 20f : -80f;
        audioMixer.SetFloat(SFXParam, dB);
    }
}
