using System.Collections;
using UnityEngine;

public class TankExplosion : MonoBehaviour
{
    [SerializeField] GameObject[] verticalExplosionParts;
    [SerializeField] GameObject[] leftHorizontalExplosionParts;
    [SerializeField] GameObject[] rightHorizontalExplosionParts;
    [SerializeField] GameObject bloodExplosion;

    [Header("Explosion Settings")]
    [SerializeField] float mainForce = 8f;
    [SerializeField] float randomForce = 4f;
    [SerializeField] float upwardForce = 2f;
    [SerializeField] float torqueForce = 10f;

    [SerializeField] GameObject mainBody;

    [SerializeField] float chanceToExplode;
    [SerializeField] float timeBeforeExplode;
    [SerializeField] KeepRigAnimation keepRigAnimation;
    public void ExplodeParts()
    {
        if(Random.value <= chanceToExplode)
        {
            StartCoroutine(ExplosionRoutine());
        }
        else
        {
            if(keepRigAnimation != null) keepRigAnimation.UnparentRig();
        }
    }

    private IEnumerator ExplosionRoutine()
    {
        yield return new WaitForSeconds(timeBeforeExplode);
        Instantiate(bloodExplosion, transform.position, Quaternion.identity);
        ExplodeArray(verticalExplosionParts, Vector3.up);
        ExplodeArray(leftHorizontalExplosionParts, Vector3.left);
        ExplodeArray(rightHorizontalExplosionParts, Vector3.right);
    }

    private void ExplodeArray(GameObject[] parts, Vector3 direction)
    {
        mainBody.SetActive(false);
        foreach (GameObject part in parts)
        {
            if (part == null) continue;
            part.transform.parent = null;
            part.SetActive(true);

            Rigidbody rb = part.GetComponent<Rigidbody>();

            if (rb == null)
                rb = part.AddComponent<Rigidbody>();

            rb.isKinematic = false;
            rb.useGravity = true;

            Vector3 randomDirection = Random.onUnitSphere * randomForce;
            Vector3 finalDirection = direction * mainForce;
            finalDirection += randomDirection;
            finalDirection += Vector3.up * upwardForce;

            rb.AddForce(finalDirection, ForceMode.Impulse);

            rb.AddTorque(Random.insideUnitSphere * torqueForce, ForceMode.Impulse);
        }
    }
}