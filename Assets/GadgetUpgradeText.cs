using TMPro;
using UnityEngine;
using DG.Tweening;

public class GadgetUpgradeText : MonoBehaviour
{
    private TMP_Text roundOverText;

    [SerializeField] float showTime = 2f;
    [SerializeField] float fadeDuration = 1f;
    private Tween currentTween;

    private void OnEnable()
    {
        Events.UpgradeEvents.GadgetSpawned += DisplayText;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.GadgetSpawned -= DisplayText;
    }

    private void Awake()
    {
        roundOverText = GetComponent<TMP_Text>();
    }

    private void DisplayText(string location)
    {

        roundOverText.text = "Gadget upgrade spawned at the " + location;

        currentTween?.Kill();

        roundOverText.alpha = 1f;

        currentTween = DOTween.Sequence()
            .AppendInterval(showTime)
            .Append(roundOverText.DOFade(0f, fadeDuration))
            .OnComplete(() => roundOverText.text = "");
    }
}