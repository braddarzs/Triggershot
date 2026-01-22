using UnityEngine;
using UnityEngine.UI;

public class CollectableIcon : MonoBehaviour
{
    [SerializeField] Sprite missingCollectableSprite;
    [SerializeField] Sprite collectedCollectableSprite;
    [SerializeField] string collectibeID;

    private Image image;

    private void Start()
    {   
        image = GetComponent<Image>();

        if(ES3.Load<bool>(collectibeID,false))
        {
            image.sprite = collectedCollectableSprite;       
        }
    }

}
