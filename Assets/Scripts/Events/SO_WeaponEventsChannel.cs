using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_WeaponEventsChannel", menuName = "Events/WeaponEventsChannel")]
public class SO_WeaponEventsChannel : ScriptableObject
{
    public Action<SO_Crosshair> OnWeaponInitialized;
    public Action OnWeaponFired;
    public Action<bool> OnBulletHit; //Crit or not
}
