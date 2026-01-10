using UnityEngine;

public class Knockback : MonoBehaviour
{

    [SerializeField] float smallKnockbackForce = 8f;
    [SerializeField] float bigKnockbackForce = 8f;


    [SerializeField] float smallUpwardForce = 1.5f;
    [SerializeField] float bigUpwardForce = 1.5f;

    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void ApplyKnockback(int damage, Vector3 sourcePosition)
    {


        if (damage > -10) return; //damage to ignore if too low

        Vector3 dir = (transform.position - sourcePosition).normalized;
        dir.y = 0;


        float force = damage >= 40 ? bigKnockbackForce : smallKnockbackForce;
        float up = damage >= 40 ? bigUpwardForce : smallUpwardForce;

        rb.linearVelocity = dir * force + Vector3.up * up;

    }

}
