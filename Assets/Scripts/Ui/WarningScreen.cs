using MoreMountains.Feedbacks;
using UnityEngine;

public class WarningScreen : MonoBehaviour
{
    [SerializeField] MMF_Player onStartFeedback;
    [SerializeField] MMF_Player onEndFeedback;
    [SerializeField] GameObject main;

    public void Init()
    {
        main.SetActive(true);
        onStartFeedback.PlayFeedbacks();
    }

    public void End()
    {
        onEndFeedback.PlayFeedbacks();
        main.SetActive(false);
    }
}
