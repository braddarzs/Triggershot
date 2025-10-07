using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] GameObject soundPlayerPrefab;
    [SerializeField] AudioSource audioSource;
    private void OnEnable()
    {
        Events.SoundEvents.PlaySound += PlaySound;
        Events.SoundEvents.AdjustMusic += AdjustMusic;
    }

    private void OnDisable()
    {
        Events.SoundEvents.PlaySound -= PlaySound;
        Events.SoundEvents.AdjustMusic -= AdjustMusic;
    }

    private void Start()
    {
        PlayMusic();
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

    private void PlayMusic()
    {
        audioSource.Play();
    }

    private void AdjustMusic(float volume,float pitch)
    {
        audioSource.volume = volume;
        audioSource.pitch = pitch;
    }
}
