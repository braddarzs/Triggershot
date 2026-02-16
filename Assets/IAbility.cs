using System.Collections;
using UnityEngine;

public interface IAbility
{
    public float GetAbilityCooldown();
    public void UseAbility();
    public IEnumerator AbilityCooldownRoutine();
}

