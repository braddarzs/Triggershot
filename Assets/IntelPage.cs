using DG.Tweening;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IntelPage : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    [Header("Hover Values")]
    [SerializeField] float hoverScale = 1.1f;
    [SerializeField] float hoverDuration = 0.15f;
    Vector3 defaultHoverScale;
    Tween hoverTween;
    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player intelUnlockFadeFeedback;
    [SerializeField] GameObject intelObject;
    private Image intelImage;
    private Button intelButton;

    [SerializeField] Sprite lockedSprite;
    [SerializeField] Sprite unlockedSprite;
    [SerializeField] string intelId;

    [SerializeField] GameObject unlockPanel;
    [SerializeField] TMP_Text unlockText;
    [SerializeField] string unlockDescription;

    private bool unlocked = false;

    private void Awake()
    {
        intelButton = intelObject.GetComponent<Button>();
        intelImage = intelObject.GetComponent<Image>();
        intelButton.enabled = false;
        defaultHoverScale = transform.localScale;
    }

    private void OnEnable()
    {
        unlocked = false;
        intelImage.sprite = lockedSprite;
        CheckIntelUnlockedStatus();
    }

    private void CheckIntelUnlockedStatus()
    {
        if(ES3.Load<bool>(intelId,false) == true)
        {
            unlocked = true;
            intelButton.enabled = true;
            intelImage.sprite = unlockedSprite;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!unlocked)
        {
            unlockPanel.SetActive(true);
            intelUnlockFadeFeedback.PlayFeedbacks();
            unlockText.text = unlockDescription;
        }
        hoverEnterFeedback.PlayFeedbacks();
        hoverTween?.Kill();
        hoverTween = transform.DOScale(defaultHoverScale * hoverScale, hoverDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!unlocked)
        {
            unlockPanel.SetActive(false);
            unlockText.text = "";
        }
        hoverTween?.Kill();
        hoverTween = transform.DOScale(defaultHoverScale, hoverDuration).SetEase(Ease.OutQuad).SetUpdate(true);
    }
}
