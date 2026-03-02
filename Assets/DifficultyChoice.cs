using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class DifficultyChoice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player hoverExitFeedback;
    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverEnterFeedback.PlayFeedbacks();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverExitFeedback.PlayFeedbacks();
    }
}
