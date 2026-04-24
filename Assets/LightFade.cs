using DG.Tweening;
using UnityEngine;

public class LightFade : MonoBehaviour
{
    private Light lightToFade;
    [SerializeField] float minimumIntensity;
    [SerializeField] float maximumIntensity;

    private void OnEnable()
    {
        lightToFade = GetComponent<Light>();
        lightToFade.intensity = minimumIntensity;

        lightToFade.DOIntensity(maximumIntensity, 2f)
               .SetLoops(-1, LoopType.Yoyo)
               .SetEase(Ease.InOutSine);
    }
}
