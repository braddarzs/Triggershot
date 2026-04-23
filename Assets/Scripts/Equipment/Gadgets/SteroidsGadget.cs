using UnityEngine;
using UnityEngine.InputSystem;

public class SteroidsGadget : Gadget
{
    [Header("Steroids Settings")]

    [SerializeField] int selfDamage = 5;

    public SO_PlayerBuff steroidsPlayerBuff;
    public SO_WeaponBuff steroidsWeaponBuff;

    public override void Ability()
    {
        if (onCooldown) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player.TryGetComponent<PlayerStatsHandler>(out PlayerStatsHandler playerStatsHandler))
        {
            playerStatsHandler.statsHandler.ApplyBuff(playerStatsHandler.activeBuffs, steroidsPlayerBuff);
        }
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        if (gun.TryGetComponent<WeaponHandler>(out WeaponHandler weaponHandler))
        {
            weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, steroidsWeaponBuff);
        }

        if (player.TryGetComponent<HealthComponent>(out HealthComponent healthComponent))
        {
            healthComponent.ChangeHealth(-selfDamage);
        }

        StartCoroutine(AbilityCooldownRoutine());
    }
}
