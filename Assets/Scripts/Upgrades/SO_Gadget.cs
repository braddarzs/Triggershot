using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Gadgets/Gadget")]
public class SO_Gadget : SO_UpgradeData
{
    public MonoBehaviour gadgetScript;
    public SO_AbilityData abilityData;

    public override void ApplyUpgrade()
    {
        Abilities playerAbilities = Events.UpgradeEvents.GetPlayerAbilities?.Invoke();

        for(int i = 0; i < playerAbilities.abilities.Length; i++)
        {
            if(playerAbilities.abilities[i] == null)
            {
                GameObject instantiatedGadget = Instantiate(gadgetScript.gameObject, playerAbilities.transform.position, Quaternion.identity, playerAbilities.transform);
                Gadget gadget = instantiatedGadget.GetComponent<Gadget>();
                playerAbilities.AddAbility(i, gadget, abilityData);
                instantiatedGadget.SetActive(true);
                return;
            }
        }
    }
}
