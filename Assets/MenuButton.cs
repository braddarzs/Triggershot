using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player hoverExitFeedback;
    [SerializeField] MMPositionShaker positionShaker;
    [SerializeField] MMRotationShaker rotationShaker;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (positionShaker != null) { positionShaker.StartShaking(); }
        if (rotationShaker != null) { rotationShaker.StartShaking(); }
        hoverExitFeedback.StopFeedbacks();
        hoverEnterFeedback.PlayFeedbacks();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (positionShaker != null) { positionShaker.Stop(); }
        if (rotationShaker != null) { rotationShaker.Stop(); }
        hoverEnterFeedback.StopFeedbacks();
        hoverExitFeedback.PlayFeedbacks();
    }
}
