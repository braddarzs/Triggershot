using TMPro;
using UnityEngine;
using DG.Tweening;

public class RoundOverText : MonoBehaviour
{
    private TMP_Text roundOverText;

    [SerializeField] float showTime = 2f;
    [SerializeField] float fadeDuration = 1f;
    private bool hasActivatedBefore = false;
    private Tween currentTween;

    [SerializeField] string firstTimeMessage = "Round Start!";
    [SerializeField] string normalMessage = "Round Start!";

    private void OnEnable()
    {
        Events.UpgradeEvents.TriggerSuitcase += DisplayText;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.TriggerSuitcase -= DisplayText;
    }

    private void Awake()
    {
        roundOverText = GetComponent<TMP_Text>();
    }

    private void DisplayText()
    {
        string textString;
        if (!hasActivatedBefore)
        {
            textString = firstTimeMessage;
            hasActivatedBefore = true;
        }
        else textString = normalMessage;

        roundOverText.text = textString;

        currentTween?.Kill();

        roundOverText.alpha = 1f;

        currentTween = DOTween.Sequence()
            .AppendInterval(showTime)
            .Append(roundOverText.DOFade(0f, fadeDuration))
            .OnComplete(() => roundOverText.text = "");
    }
}