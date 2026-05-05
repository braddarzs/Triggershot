using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class IntelPage : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [Header("Hover Values")]
    [SerializeField] float hoverScale = 1.1f;
    [SerializeField] float hoverDuration = 0.15f;
    Vector3 defaultHoverScale;
    Tween hoverTween;
    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] GameObject intelObject;

    [SerializeField] string intelId;

    private void Awake()
    {
        defaultHoverScale = transform.localScale;
    }

    private void OnEnable()
    {
        intelObject.SetActive(false);
        CheckIntelUnlockedStatus();
    }

    private void CheckIntelUnlockedStatus()
    {
        if(ES3.Load<bool>(intelId,false) == true)
        {
            intelObject.SetActive(true);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverEnterFeedback.PlayFeedbacks();
        hoverTween?.Kill();
        hoverTween = transform.DOScale(defaultHoverScale * hoverScale, hoverDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverTween?.Kill();
        hoverTween = transform.DOScale(defaultHoverScale, hoverDuration).SetEase(Ease.OutQuad).SetUpdate(true);
    }
}
