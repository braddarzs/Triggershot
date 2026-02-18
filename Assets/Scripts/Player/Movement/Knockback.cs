using UnityEngine;

public class Knockback : MonoBehaviour
{

    [SerializeField] float smallUpwardForce = 1.5f;
    [SerializeField] float bigUpwardForce = 1.5f;

    public PlayerStatsHandler playerStatsHandler;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerStatsHandler = GetComponent<PlayerStatsHandler>();
    }

    public void ApplyKnockback(int damage, Vector3 sourcePosition)
    {


        if (damage > -10) return; //damage to ignore if too low

        Vector3 dir = (transform.position - sourcePosition).normalized;
        dir.y = 0;


        float force = damage >= 40 ? playerStatsHandler.FinalBigKnockback : playerStatsHandler.FinalSmallKnockback;
        float up = damage >= 40 ? bigUpwardForce : smallUpwardForce;

        rb.linearVelocity = dir * force + Vector3.up * up;

    }

}
