using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PullGadget : Gadget
{
    [Header("Grenade Settings")]
    [SerializeField] GameObject pullPrefab;

    [SerializeField] float horizontalStrength = 15f;
    [SerializeField] float verticalStrength = 15f;
    [SerializeField] float pullStrength = 1f;
    [SerializeField] float pullRange = 1f;
    [SerializeField] float pullDuration = 1f;
    [SerializeField] LayerMask raycastDirectionMask;

    public override void Ability()
    {
        if (pullPrefab == null || onCooldown) return;

        GameObject pull = Instantiate(
            pullPrefab,
            transform.position,
            transform.rotation
        );

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);


        Ray ray = Camera.main.ScreenPointToRay(screenCenter);
        Vector3 shootDirection = ray.direction;

        Vector3 aimPoint;
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f,raycastDirectionMask))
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


        Rigidbody rb = pull.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 forwardVelocity = shootDirection * horizontalStrength;
            Vector3 upwardVelocity = Vector3.up * verticalStrength;

            rb.linearVelocity = forwardVelocity + upwardVelocity;
        }

        Pull pullScript = pull.GetComponent<Pull>();
        if (pullScript != null)
        {
            pullScript.Init(pullStrength, pullRange,pullDuration);
        }

        StartCoroutine(AbilityCooldownRoutine());
    }
}
