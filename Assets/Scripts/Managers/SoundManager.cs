using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] GameObject soundPlayerPrefab;
    [SerializeField] AudioSource audioSource;
    public float musicVolume;
    public float sfxVolume;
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

    private void PlaySound(AudioClip audioClip,GameObject parent,Vector3 pos, bool attach,float volume,float minPitch,float maxPitch)
    {
        GameObject soundPlayer = Instantiate(soundPlayerPrefab);
        AudioSource audioSource = soundPlayer.GetComponent<AudioSource>();
        audioSource.volume = volume * sfxVolume;
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        if(attach) soundPlayer.transform.parent = parent.transform;

        soundPlayer.transform.position = pos;
        audioSource.clip = audioClip;
        audioSource.Play();

        Destroy(soundPlayer,audioClip.length);
    }

    private void PlayMusic()
    {
        audioSource.Play();
    }

    public void AdjustMusic(float? volume,float? pitch)
    {
        if(volume.HasValue)
        {
            audioSource.volume = volume.Value * musicVolume;
        }

        if (pitch.HasValue)
        {
            audioSource.pitch = pitch.Value;
        }
    }
}
