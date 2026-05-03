using UnityEngine;
using UnityEngine.UI;

public class IntelDisplayHandler : MonoBehaviour
{
    [SerializeField] GameObject intelDisplay;
    [SerializeField] Image intelDisplayImage;

    public void CloseIntel()
    {
        gameObject.SetActive(false);
    }

    public void DisplayIntel(Sprite intelSprite)
    {
        intelDisplay.SetActive(true);
        intelDisplayImage.sprite = intelSprite;
    }

    public void CloseIntelDisplay()
    {
        intelDisplay.SetActive(false);
    }
}
