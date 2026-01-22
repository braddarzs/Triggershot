using UnityEngine;
using UnityEngine.InputSystem;

public class GrenadeGadget : Gadget
{
    [Header("Grenade Settings")]
    [SerializeField] GameObject grenadePrefab;

    [SerializeField] int explosiveDamage = 100;
    [SerializeField] float explosiveRange = 5f;
    [SerializeField] float horizontalStrength = 15f; 
    [SerializeField] float verticalStrength = 15f;
    [SerializeField] float fuseTime = 1f;


    public override void Use()
    {
        if (grenadePrefab == null || currentGadgetCount <= 0 || onCooldown) return;

        currentGadgetCount--;

        GameObject grenade = Instantiate(
            grenadePrefab,
            transform.position,
            transform.rotation
        );

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = Camera.main.ScreenPointToRay(screenCenter);
        Vector3 shootDirection = ray.direction;

        Vector3 targetPoint = ray.GetPoint(20f);

        shootDirection = (targetPoint - transform.position).normalized;


        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 throwDir = shootDirection + Vector3.up * verticalStrength;
            rb.linearVelocity = throwDir.normalized * horizontalStrength;
        }

        Grenade grenadeScript = grenade.GetComponent<Grenade>();
        if (grenadeScript != null)
        {
            grenadeScript.Init(explosiveDamage, explosiveRange, fuseTime);
        }

        StartCoroutine(CooldownRoutine());
    }
}
