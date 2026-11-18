using UnityEngine;

//This script is used to hold and play the background music for each lvl. Needed since audiomanager persists across scenes and only calls Start once
public class LevelMusic : MonoBehaviour
{
    [SerializeField] private AudioClip musicClip;
    void Start()
    {
        AudioManager.Instance.PlayMusic(musicClip);
    }

}
