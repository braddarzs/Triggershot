using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player hoverExitFeedback;

    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverExitFeedback.StopFeedbacks();
        hoverEnterFeedback.PlayFeedbacks();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverEnterFeedback.StopFeedbacks();
        hoverExitFeedback.PlayFeedbacks();
    }
}
