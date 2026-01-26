using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

public class CollectableIcon : MonoBehaviour
{
    [SerializeField] Sprite missingCollectableSprite;
    [SerializeField] Sprite collectedCollectableSprite;
    [SerializeField] string collectibeID;

    [SerializeField] MMF_Player collectedFeedback;
    [SerializeField] MMF_Player nonCollectedFeedback;
    private Image image;


    public void CollectableReveal()
    {

        image = GetComponent<Image>();

        if (ES3.Load<bool>(collectibeID, false))
        {
            collectedFeedback.PlayFeedbacks();
            image.sprite = collectedCollectableSprite;
        }
        else
        {
            nonCollectedFeedback.PlayFeedbacks();
        }
    }

}
