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

    private void Start()
    {
        UpdateMaxAmmo();
    }

    private void UpdateCurrentBullets(int bulletCount)
    {
        currentBullets.text = bulletCount.ToString();
    }

    private void UpdateMaxAmmo()
    {
        maxBullets.text = Events.PlayerEvents.GetMagazineSize().ToString();
    }
}
