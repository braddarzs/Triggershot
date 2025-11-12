using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class OverlayEffect : MonoBehaviour
{
    [SerializeField] private Canvas canvas;

    public void WholeOverlayPulse(GameObject overlayPrefab, float holdDuration, float inDuration, float outDuration)
    {
        GameObject overlay = Instantiate(overlayPrefab, canvas.transform);
        Image image = overlay.GetComponent<Image>();

        Color color = image.color;
        color.a = 0f;
        image.color = color;

        DOTween.Sequence()
            .Append(image.DOFade(1f, inDuration))
            .AppendInterval(holdDuration)
            .Append(image.DOFade(0f, outDuration))
            .OnComplete(() => Destroy(overlay));
    }

    public GameObject BeginOverlayPulse(GameObject overlayPrefab, float inDuration)
    {
        GameObject overlay = Instantiate(overlayPrefab, canvas.transform);
        Image image = overlay.GetComponent<Image>();

        Color color = image.color;
        color.a = 0f;
        image.color = color;

        image.DOFade(1f, inDuration);
        return overlay;
    }

    public void EndOverlayPulse(GameObject overlay, float outDuration = 0.2f)
    {
        Image image = overlay.GetComponent<Image>();

        image.DOFade(0f, outDuration).OnComplete(() => Destroy(overlay));
    }
}