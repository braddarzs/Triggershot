using MoreMountains.Feedbacks;
using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    public MMF_Player openFeedback;
    public MMF_Player closeFeedback;


    public void OpenDoor()
    {
        openFeedback.PlayFeedbacks();
    }

    public void CloseDoor()
    {
        closeFeedback.PlayFeedbacks();
    }


}
