using MoreMountains.Feedbacks;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SteroidsGadget : Gadget
{
    [Header("Steroids Settings")]

    public int selfDamage = 5;

    public List<SO_PlayerBuff> steroidsPlayerBuffs = new List<SO_PlayerBuff>();
    public List<SO_WeaponBuff> steroidsWeaponBuffs = new List<SO_WeaponBuff>();
    [SerializeField] MMF_Player steroidsFeedback;
    public override void Ability()
    {
        if (onCooldown) return;
        steroidsFeedback.PlayFeedbacks();
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player.TryGetComponent<PlayerStatsHandler>(out PlayerStatsHandler playerStatsHandler))
        {
            foreach(SO_PlayerBuff playerBuff in steroidsPlayerBuffs)
            {
                playerStatsHandler.statsHandler.ApplyBuff(playerStatsHandler.activeBuffs, playerBuff);
            }

        }
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        if (gun.TryGetComponent<WeaponHandler>(out WeaponHandler weaponHandler))
        {
            foreach (SO_WeaponBuff weaponBuff in steroidsWeaponBuffs)
            {
                weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, weaponBuff);
            }
        }

        if (player.TryGetComponent<HealthComponent>(out HealthComponent healthComponent))
        {
            healthComponent.ChangeHealth(-selfDamage);
        }

        StartCoroutine(AbilityCooldownRoutine());
    }
}
