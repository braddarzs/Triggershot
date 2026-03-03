using UnityEngine;

public class AbilitiesUI : MonoBehaviour
{
    [SerializeField] AbilityPanel dashPanel;

    [SerializeField] AbilityPanel[] abilityPanels;
    [SerializeField] SO_AbilityData dashData;
    [SerializeField] SO_AbilitiesEventsChannel abilitiesEventsChannel;
    [SerializeField] SO_MovementEventsChannel movementsEventsChannel;

    private void OnEnable()
    {
        abilitiesEventsChannel.OnAbilityInitialized += InitializeAbility;
        abilitiesEventsChannel.OnAbilityUsed += AbilityUsed;
        movementsEventsChannel.OnDash += DashUsed;
    }

    private void OnDisable()
    {
        abilitiesEventsChannel.OnAbilityInitialized -= InitializeAbility;
        abilitiesEventsChannel.OnAbilityUsed -= AbilityUsed;
        movementsEventsChannel.OnDash -= DashUsed;
    }

    private void Start()
    {
        dashPanel.Init(dashData);
    }

    private void InitializeAbility(SO_AbilityData abilityData, int abilityID)
    {
        print("initializing ability");
        abilityPanels[abilityID].Init(abilityData);
    }

    private void AbilityUsed(int abilityID,float abilityCooldown)
    {
        abilityPanels[abilityID].StartCooldown(abilityCooldown);
    }

    private void DashUsed(float dashCooldown)
    {
        dashPanel.StartCooldown(dashCooldown);
    }

}
