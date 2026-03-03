using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] SO_WeaponEventsChannel weaponEvents;

    [Header("On Hit Settings")]
    [SerializeField] Image onHitImage;
    [SerializeField] Image onKillImage;
    [SerializeField] Color regularHitColour;
    [SerializeField] Color criticalHitColour;
    [SerializeField] Color killColour;
    [SerializeField] float regularHitSize;
    [SerializeField] float criticalHitSize;
    [SerializeField] float killSize;
    [SerializeField] MMF_Player criticalFeedback;
    [SerializeField] MMF_Player regularFeedback;
    [SerializeField] MMF_Player killFeedback;

    [SerializeField] Image crosshairImage;
    private SO_Crosshair crosshairSettings;

    private void Awake()
    {
    }

    private void OnEnable()
    {
        weaponEvents.OnWeaponInitialized += Init;
        weaponEvents.OnBulletHit += OnBulletHit;
        Events.EnemyEvents.EnemyDeath += OnEnemyKilled;
    }

    private void OnDisable()
    {
        weaponEvents.OnBulletHit -= OnBulletHit;
        weaponEvents.OnWeaponInitialized -= Init;
        Events.EnemyEvents.EnemyDeath -= OnEnemyKilled;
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

    private void OnEnemyKilled(Vector3 _)
    {
        onHitImage.color = killColour;
        onHitImage.rectTransform.sizeDelta = new Vector2(killSize, killSize);
        killFeedback.PlayFeedbacks();
    }

    private void OnBulletHit(bool isCriticalHit)
    {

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
