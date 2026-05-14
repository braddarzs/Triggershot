using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class MedkitGadget : Gadget
{
    [Header("Medkit Settings")]

    public int medkitHeal;
    [SerializeField] MMF_Player healFeedback;

    public override void Ability()
    {
        if (onCooldown) return;
        healFeedback.PlayFeedbacks();
        PlayerController playerController = transform.root.GetComponent<PlayerController>();
        if(playerController != null )
        {
            playerController.gameObject.GetComponent<HealthComponent>().ChangeHealth(medkitHeal);
        }

        StartCoroutine(AbilityCooldownRoutine());
    }
}

