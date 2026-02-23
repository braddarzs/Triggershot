using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_AbilitiesEventsChannel", menuName = "Events/AbilitiesEventsChannel")]
public class SO_AbilitiesEventsChannel : ScriptableObject
{
    public Action<SO_AbilityData,int> OnAbilityInitialized; //ability number
    public Action<int,float> OnAbilityUsed; //ability number and cooldown
    public Action<bool> OnBulletHit; //Crit or not
}
