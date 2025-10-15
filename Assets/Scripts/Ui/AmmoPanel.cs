using TMPro;
using UnityEngine;

public class AmmoPanel : MonoBehaviour
{
    [SerializeField] TMP_Text currentBullets;
    [SerializeField] TMP_Text maxBullets;

    private void OnEnable()
    {
        Events.PlayerEvents.UpdateBullets += UpdateCurrentBullets;
    }

    private void OnDisable()
    {
        Events.PlayerEvents.UpdateBullets -= UpdateCurrentBullets;
    }


    private void UpdateCurrentBullets(int bulletCount,int maxBulletsCount)
    {
        currentBullets.text = bulletCount.ToString();
        maxBullets.text = maxBulletsCount.ToString();
    }

}
