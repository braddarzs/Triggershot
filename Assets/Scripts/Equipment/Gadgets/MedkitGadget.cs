using UnityEngine;
using UnityEngine.InputSystem;

public class MedkitGadget : Gadget
{
    [Header("Medkit Settings")]

    [SerializeField] int medkitHeal;
 
    public override void Use()
    {
        if (currentGadgetCount <= 0 || onCooldown) return;

        currentGadgetCount--;

        PlayerController playerController = GameManager.Instance.playerController;
        if(playerController != null )
        {
            playerController.gameObject.GetComponent<HealthComponent>().ChangeHealth(medkitHeal);
        }

        StartCoroutine(CooldownRoutine());
    }
}

