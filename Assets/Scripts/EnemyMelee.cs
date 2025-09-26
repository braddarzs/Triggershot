using UnityEngine;

public class EnemyMelee : MeleeAttack
{


    public override void Start()
    {
        base.Start();
    }

    private void Update()
    {
        if(attackRange.inRange && onCooldown == false)
        {
            base.Attack();
        }
    }

}
