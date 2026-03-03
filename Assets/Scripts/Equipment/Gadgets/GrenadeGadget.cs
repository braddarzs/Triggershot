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
    [SerializeField] LayerMask raycastDirectionMask;

    public override void Ability()
    {
        if (grenadePrefab == null || onCooldown) return;

        GameObject grenade = Instantiate(
            grenadePrefab,
            transform.position,
            transform.rotation
        );

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);


        Ray ray = Camera.main.ScreenPointToRay(screenCenter);
        Vector3 shootDirection = ray.direction;

        Vector3 aimPoint;
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            aimPoint = hit.point;
            float distanceFromCamera = Vector3.Distance(Camera.main.transform.position, aimPoint);

            if (distanceFromCamera < 3f)
            {
                aimPoint = ray.GetPoint(100f);
            }

        }
        else aimPoint = ray.GetPoint(100);

        shootDirection = (aimPoint - transform.position).normalized;


        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 forwardVelocity = shootDirection * horizontalStrength;
            Vector3 upwardVelocity = Vector3.up * verticalStrength;

            rb.linearVelocity = forwardVelocity + upwardVelocity;
        }

        Grenade grenadeScript = grenade.GetComponent<Grenade>();
        if (grenadeScript != null)
        {
            grenadeScript.Init(explosiveDamage, explosiveRange, fuseTime);
        }

        StartCoroutine(AbilityCooldownRoutine());
    }
}
