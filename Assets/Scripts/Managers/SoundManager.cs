using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    [SerializeField] MMF_Player musicFeedback;

    private void Start()
    {
        MMSoundManager.Instance.SetVolumeMusic(ES3.Load("Music", 1f));
        MMSoundManager.Instance.SetVolumeSfx(ES3.Load("SFX", 1f));
    }


    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        print("Playing music");
        GameObject.FindGameObjectWithTag("MusicManager").GetComponent<MMF_Player>().PlayFeedbacks();
    }
}
