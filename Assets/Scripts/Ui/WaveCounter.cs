using TMPro;
using UnityEngine;

public class WaveCounter : MonoBehaviour
{
    [SerializeField] TMP_Text waveCounter;

    private void OnEnable()
    {
        Events.WaveEvents.WaveEnded += UpdateCounter;
    }

    private void OnDisable()
    {
        Events.WaveEvents.WaveEnded -= UpdateCounter;
    }

    private void UpdateCounter(int newWave)
    {
        waveCounter.text = newWave.ToString();
    }
}
