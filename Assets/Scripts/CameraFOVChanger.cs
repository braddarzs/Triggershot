using DG.Tweening;
using UnityEngine;

public class CameraFOVChanger : MonoBehaviour
{

    private float normalFOV = 60f;
    private Tween fovTween;
    [SerializeField] Camera Camera;

    private bool isHeld;

    private void Start()
    {
        normalFOV = Camera.fieldOfView;
    }

    public void WholeFOVPulse(float targetFOV, float holdDuration, float inDuration, float outDuration)
    {
        fovTween?.Kill();
        isHeld = false;

        Sequence seq = DOTween.Sequence();

        seq.Append(Camera.DOFieldOfView(targetFOV, inDuration).SetEase(Ease.OutQuad));
        seq.AppendInterval(holdDuration);
        seq.Append(Camera.DOFieldOfView(normalFOV, outDuration).SetEase(Ease.InOutQuad));

        fovTween = seq;
    }

    public void BeginFOVPulse(float targetFOV, float inDuration)
    {
        if (isHeld) return;

        fovTween?.Kill();
        fovTween = Camera.DOFieldOfView(targetFOV, inDuration).SetEase(Ease.OutQuad);
        isHeld = true;
    }

    public void EndFOVPulse(float outDuration = 0.2f)
    {
        if (!isHeld) return;

        fovTween?.Kill();
        fovTween = Camera.DOFieldOfView(normalFOV, outDuration).SetEase(Ease.InOutQuad);
        isHeld = false;
    }

    public void ResetFOV()
    {
        fovTween?.Kill();
        Camera.fieldOfView = normalFOV;
        isHeld = false;
    }
}

