using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] GameObject soundPlayerPrefab;

    private void OnEnable()
    {
        Events.SoundEvents.PlaySound += PlaySound;
    }

    private void OnDisable()
    {
        Events.SoundEvents.PlaySound -= PlaySound;
    }

    private void PlaySound(AudioClip audioClip,GameObject parent,bool attach,float volume,float minPitch,float maxPitch)
    {
        GameObject soundPlayer = Instantiate(soundPlayerPrefab);
        AudioSource audioSource = soundPlayer.GetComponent<AudioSource>();
        audioSource.volume = volume;
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        if(attach) soundPlayer.transform.parent = parent.transform;

        soundPlayer.transform.position = parent.transform.position;
        audioSource.clip = audioClip;
        audioSource.Play();

        Destroy(soundPlayer,audioClip.length);
    }
}
