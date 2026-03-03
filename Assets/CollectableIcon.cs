using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

public class CollectableIcon : MonoBehaviour
{
    [SerializeField] Sprite missingCollectableSprite;
    [SerializeField] Sprite collectedCollectableSprite;
    [SerializeField] int collectableNumber;

    [SerializeField] MMF_Player collectedFeedback;
    [SerializeField] MMF_Player nonCollectedFeedback;
    private Image image;


    public void CollectableReveal(string collectableId)
    {

        image = GetComponent<Image>();
        string saveKey = $"{collectableId}{collectableNumber}";
        print(saveKey);
        if (ES3.Load<bool>(saveKey, false))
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
