using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelChoice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player hoverExitFeedback;
    [SerializeField] MMF_Player selectedFeedback;
    [SerializeField] MMF_Player weaponSelectFeedback;
    [SerializeField] LevelSelect levelSelect;
    [SerializeField] SelectScreenSO selectScreenSO;
    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverEnterFeedback.PlayFeedbacks();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverExitFeedback.PlayFeedbacks();
    }

    public void Selected(string level)
    {
        levelSelect.LevelSelected(level, selectedFeedback, weaponSelectFeedback,selectScreenSO);
    }
}
