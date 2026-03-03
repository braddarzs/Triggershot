using UnityEngine;
using UnityEngine.UI;

public class EndScreenCollectable : MonoBehaviour
{
    [SerializeField] string collectableId;
    [SerializeField] Image collectableImage;
    [SerializeField] Sprite collectableFoundSprite;

    public void Init()
    {
        bool hasCollectable = ES3.Load<bool>(collectableId,false);

        if (!hasCollectable) return;

        collectableImage.sprite = collectableFoundSprite;
    }
}
