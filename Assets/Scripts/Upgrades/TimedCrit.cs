using System;
using System.Collections;
using UnityEngine;

public class TimedCrit : MonoBehaviour
{
    private float timeBetweenCrit;

    private SO_Buff critBuff;
    private bool buffActive;
    private Coroutine critRoutine;
    private GunHandler currentGun;
    private bool initialized;
    private WeaponHandler weaponHandler;
    private void OnDisable()
    {
        if (!initialized || currentGun == null) return;
        currentGun.OnFired -= OnFire;
    }

    public void Init(GameObject weapon, float time, SO_Buff buff)
    {
        initialized = true;
        weaponHandler = weapon.GetComponent<WeaponHandler>();
        timeBetweenCrit = time;
        critBuff = buff;
        currentGun = GetComponent<EquipmentHandler>().currentGun;
        currentGun.OnFired += OnFire;
    }

    private void OnFire()
    {
        if(buffActive)
        {
            StartCoroutine(CritCharge());
        }
        else
        {
            if (critRoutine == null)
            {
                critRoutine = StartCoroutine(CritCharge());
            }
        }
    }

    private IEnumerator CritCharge()
    {
        weaponHandler.statsHandler.RemoveBuff(weaponHandler.activeBuffs, critBuff);
        buffActive = false;
        yield return new WaitForSeconds(timeBetweenCrit);

        weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, critBuff);
        buffActive = true;
        critRoutine = null;
    }
}
