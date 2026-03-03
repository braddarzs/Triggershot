using UnityEngine;
using UnityEngine.InputSystem;

public class MedkitGadget : Gadget
{
    [Header("Medkit Settings")]

    [SerializeField] int medkitHeal;
 
    public override void Ability()
    {
        if (onCooldown) return;

        PlayerController playerController = transform.root.GetComponent<PlayerController>();
        if(playerController != null )
        {
            playerController.gameObject.GetComponent<HealthComponent>().ChangeHealth(medkitHeal);
        }

        StartCoroutine(AbilityCooldownRoutine());
    }
}

