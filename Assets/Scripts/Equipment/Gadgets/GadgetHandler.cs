using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum AbilityType
{
    None,
    Grenade,
    Steroids,
    Medkit
}

public class Gadget : MonoBehaviour, IAbility
{
    public float cooldownLength;
    public bool onCooldown;
    public SO_AbilityData abilityData;
    public AbilityType abilityType;
    public float GetAbilityCooldown() => cooldownLength;

    public void UseAbility()
    {
        Ability();
    }

    public virtual void Ability()
    {

    }

    public IEnumerator AbilityCooldownRoutine()
    {
        onCooldown = true;
        yield return new WaitForSeconds(cooldownLength);
        onCooldown = false;
    }
}
