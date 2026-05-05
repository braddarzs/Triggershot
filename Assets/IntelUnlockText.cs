using DG.Tweening;
using TMPro;
using UnityEngine;

public class IntelUnlockText : MonoBehaviour
{
    TMP_Text intelText;
    [SerializeField] float showTime = 2f;
    [SerializeField] float fadeDuration = 1f;
    private Tween currentTween;
    private void Start()
    {
        intelText = GetComponent<TMP_Text>();
    }
    private void OnEnable()
    {
        Events.GameEvents.IntelCollected += DisplayText;
    }

    private void OnDisable()
    {
        Events.GameEvents.IntelCollected -= DisplayText;
    }

    private void DisplayText()
    {
        intelText.text = "Intel Unlocked!";
        currentTween?.Kill();

        intelText.alpha = 1f;

        currentTween = DOTween.Sequence()
            .AppendInterval(showTime)
            .Append(intelText.DOFade(0f, fadeDuration))
            .OnComplete(() => intelText.text = "");
    }
}
