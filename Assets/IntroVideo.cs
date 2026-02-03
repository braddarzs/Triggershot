using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class IntroVideo : MonoBehaviour
{
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] GameObject videoRoot;

    [SerializeField] InputActionReference skipAction;

    [SerializeField] MMF_Player onPlayFeedback;
    [SerializeField] MMF_Player onStopFeedback;


    private void OnEnable()
    {
        skipAction.action.performed += OnSkipVideo;
        videoPlayer.loopPointReached += OnVideoFinished;

    }

    private void OnDisable()
    {
        skipAction.action.performed -= OnSkipVideo;
        videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private void OnSkipVideo(InputAction.CallbackContext ctx)
    {
        OnVideoFinished(videoPlayer);
    }

    public void PlayVideo()
    {
        onPlayFeedback.PlayFeedbacks();
        videoRoot.SetActive(true);
        videoPlayer.Play();
    }


    void OnVideoFinished(VideoPlayer ignore)
    {
        onStopFeedback.PlayFeedbacks();
        videoRoot.SetActive(false);
        videoPlayer.Stop();
    }
}
