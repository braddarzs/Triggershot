using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] SO_WeaponEventsChannel weaponEvents;

    [Header("On Hit Settings")]
    [SerializeField] Image onHitImage;
    [SerializeField] Color regularHitColour;
    [SerializeField] Color criticalHitColour;
    [SerializeField] float regularHitSize;
    [SerializeField] float criticalHitSize;
    [SerializeField] MMF_Player criticalFeedback;
    [SerializeField] MMF_Player regularFeedback;

    [SerializeField] Image crosshairImage;
    private SO_Crosshair crosshairSettings;

    private void Awake()
    {
    }

    private void OnEnable()
    {
        weaponEvents.OnWeaponInitialized += Init;
        weaponEvents.OnBulletHit += OnBulletHit;
    }

    private void OnDisable()
    {
        weaponEvents.OnBulletHit -= OnBulletHit;
        weaponEvents.OnWeaponInitialized -= Init;
    }

    private void Init(SO_Crosshair settings)
    {
        print("here");
        print(settings.crosshairSprite.name);
        crosshairSettings = settings;
        crosshairImage.color = crosshairSettings.crosshairColour;
        crosshairImage.sprite = crosshairSettings.crosshairSprite;
        float size = crosshairSettings.baseCrosshairSize;
        crosshairImage.rectTransform.sizeDelta = new Vector2(size, size);
    }
    
    private void OnBulletHit(bool isCriticalHit)
    {
        print(isCriticalHit);
        if(isCriticalHit)
        {
            onHitImage.color = criticalHitColour;
            onHitImage.rectTransform.sizeDelta = new Vector2(criticalHitSize, criticalHitSize);
            criticalFeedback.PlayFeedbacks();
        }
        else
        {
            onHitImage.color = regularHitColour;
            onHitImage.rectTransform.sizeDelta = new Vector2(regularHitSize, regularHitSize);
            regularFeedback.PlayFeedbacks();
        }
    }
}
