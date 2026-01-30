using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeBackgroundIcon : MonoBehaviour
{

    private Tween currentTween;

    public void Init(SO_UpgradeData upgradeData)
    {
        GetRarityAnimation(upgradeData);
    }

    private void GetRarityAnimation(SO_UpgradeData upgradeData)
    {
        switch (upgradeData.upgradeRarity)
        {
            case Rarity.Common:
                CommonAnimation();
                break;

            case Rarity.Rare:
                RareAnimation();
                break;

            case Rarity.Legendary:
                LegendaryAnimation();
                break;

            default:
                CommonAnimation();
                break;
        }
    }

    private void CommonAnimation()
    {
        currentTween?.Kill();

        currentTween = transform
            .DOLocalRotate(new Vector3(0f, 0f, 360f), 0, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetUpdate(true);
    }

    private void RareAnimation()
    {
        currentTween?.Kill();

        currentTween = transform
            .DOLocalRotate(new Vector3(0f, 0f, 360f), 10
            , RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetUpdate(true);
    }

    private void LegendaryAnimation()
    {
        currentTween?.Kill();

        currentTween = transform
            .DOLocalRotate(new Vector3(0f, 0f, 360f), 10, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetUpdate(true);
    }


}
