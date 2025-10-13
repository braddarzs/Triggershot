using UnityEngine;

public class EnemyMelee : MeleeAttack
{
    [SerializeField] Animator animator;

    public override void Start()
    {
        base.Start();
    }

    private void Update()
    {
        if (attackRange.inRange && onCooldown == false)
        {
            animator.SetTrigger("Attack");
            base.Attack();

        }
    }

}
