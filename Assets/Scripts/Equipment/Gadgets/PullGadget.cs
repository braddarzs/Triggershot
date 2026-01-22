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

    public override void Use()
    {
        if (pullPrefab == null || currentGadgetCount <= 0 || onCooldown) return;

        currentGadgetCount--;

        GameObject pull = Instantiate(
            pullPrefab,
            transform.position,
            transform.rotation
        );

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = Camera.main.ScreenPointToRay(screenCenter);
        Vector3 shootDirection = ray.direction;

        Vector3 targetPoint = ray.GetPoint(20f);

        shootDirection = (targetPoint - transform.position).normalized;


        Rigidbody rb = pull.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 throwDir = shootDirection + Vector3.up * verticalStrength;
            rb.linearVelocity = throwDir.normalized * horizontalStrength;
        }

        Pull pullScript = pull.GetComponent<Pull>();
        if (pullScript != null)
        {
            pullScript.Init(pullStrength, pullRange,pullDuration);
        }

        StartCoroutine(CooldownRoutine());
    }
}
