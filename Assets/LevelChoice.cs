using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelChoice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player hoverExitFeedback;
    [SerializeField] MMF_Player selectedFeedback;
    [SerializeField] LevelSelect levelSelect;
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

    public void Selected(string level)
    {
        levelSelect.LevelSelected(level, selectedFeedback);
    }
}
