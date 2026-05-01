using UnityEngine;
using UnityEngine.InputSystem;

public class Abilities : MonoBehaviour
{
    public MonoBehaviour[] abilities = new MonoBehaviour[4];
    [SerializeField] private InputActionReference[] abilityButtons = new InputActionReference[4];
    [SerializeField] SO_AbilitiesEventsChannel abilitiesEventsChannel;
    [SerializeField] PlayerController playerController;
    private void OnEnable()
    {
        Events.UpgradeEvents.GetPlayerAbilities += () => this;

        for (int i = 0; i < abilityButtons.Length; i++)
        {
            int index = i;
            abilityButtons[i].action.performed += ctx => ActivateAbility(index);
            abilityButtons[i].action.Enable();
        }
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.GetPlayerAbilities -= () => this;
        for (int i = 0; i < abilityButtons.Length; i++)
        {
            abilityButtons[i].action.Disable();
        }
    }

    public void AddAbility(int index,MonoBehaviour abilityScript,SO_AbilityData abilityData)
    {
        abilities[index] = abilityScript;
        abilitiesEventsChannel.OnAbilityInitialized?.Invoke(abilityData, index);
    }

    private void ActivateAbility(int index)
    {
        if (index < 0 || index >= abilities.Length || playerController.isPassive)
            return;

        if (abilities[index] is IAbility ability)
        {
            ability.UseAbility();
            abilitiesEventsChannel.OnAbilityUsed?.Invoke(index, ability.GetAbilityCooldown());
        }
    }
}
