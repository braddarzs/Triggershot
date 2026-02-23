using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gadget : MonoBehaviour, IAbility
{
    public float cooldownLength;
    public bool onCooldown;
    public SO_AbilityData abilityData;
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
