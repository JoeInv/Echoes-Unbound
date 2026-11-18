using TMPro;
using UnityEngine;

//This script controls the wave counter and uses Spawner to keep it updated
public class WaveCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text wavesText;
    public void UpdateWaves(int current, int total)
    {
        wavesText.text = $"Wave {current}/{total}";
    }
}
