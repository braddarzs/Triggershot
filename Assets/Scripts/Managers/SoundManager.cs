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
        musicFeedback.PlayFeedbacks();
        Debug.Log("Tried to play music feedback");
        if (Input.GetKeyDown(KeyCode.M))
        {
            musicFeedback.PlayFeedbacks();
        }
    }


}
