using UnityEngine;
using UnityEngine.InputSystem;

public class GrenadeGadget : Gadget
{
    [Header("Grenade Settings")]
    [SerializeField] GameObject grenadePrefab;

    [SerializeField] int explosiveDamage = 100;
    [SerializeField] float explosiveRange = 5f;
    [SerializeField] float grenadeSpeed = 15f;
    [SerializeField] float fuseTime = 2.5f;


    public override void Use()
    {
        if (grenadePrefab == null || currentGadgetCount <= 0 || onCooldown) return;

        GameObject grenade = Instantiate(
            grenadePrefab,
            transform.position,
            transform.rotation
        );

        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 throwDir = transform.forward + Vector3.up * 0.2f;
            rb.linearVelocity = throwDir.normalized * grenadeSpeed;
        }

        Grenade grenadeScript = grenade.GetComponent<Grenade>();
        if (grenadeScript != null)
        {
            grenadeScript.Init(explosiveDamage, explosiveRange, fuseTime);
        }

        StartCoroutine(CooldownRoutine());
    }
}
