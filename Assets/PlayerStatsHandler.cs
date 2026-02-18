using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatsHandler : MonoBehaviour
{
    public float FinalVerticalJump
    {
        get
        {
            float value = basePlayerStats.verticalJumpForce;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.verticalJumpForce);

            return value;
        }
    }
    public float FinalHorizontalJump
    {
        get
        {
            float value = basePlayerStats.horizontalJumpForce;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.horizontalJumpForce);

            return value;
        }
    }
    public float FinalVerticalSlideJump
    {
        get
        {
            float value = basePlayerStats.verticalJumpSlideForce;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.verticalJumpSlideForce);

            return value;
        }
    }
    public float FinalHorizontalSlideJump
    {
        get
        {
            float value = basePlayerStats.horizontalJumpSlideForce;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.horizontalJumpSlideForce);

            return value;
        }
    }
    public float FinalSlideForce
    {
        get
        {
            float value = basePlayerStats.slideForce;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.slideForce);

            return value;
        }
    }
    public float FinalSlideSteer
    {
        get
        {
            float value = basePlayerStats.slideSteerStrength;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.slideSteerStrength);

            return value;
        }
    }
    public float FinalSlideMaxSpeed
    {
        get
        {
            float value = basePlayerStats.slideMaxSpeed;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.slideMaxSpeed);

            return value;
        }
    }
    public float FinalDashCooldown
    {
        get
        {
            float value = basePlayerStats.dashCooldown;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.dashCooldown);

            return value;
        }
    }
    public float FinalDashStrength
    {
        get
        {
            float value = basePlayerStats.dashStrength;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.dashStrength);

            return value;
        }
    }
    public float FinalMoveSpeed
    {
        get
        {
            float value = basePlayerStats.moveSpeed;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.moveSpeed);

            return value;
        }
    }
    public float FinalMaxHealth
    {
        get
        {
            float value = basePlayerStats.maxHealth;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.maxHealth);

            return value;
        }
    }
    public float FinalSmallKnockback
    {
        get
        {
            float value = basePlayerStats.smallKnockbackForce;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.smallKnockbackForce);

            return value;
        }
    }
    public float FinalBigKnockback
    {
        get
        {
            float value = basePlayerStats.bigKnockbackForce;

            foreach (var buff in activeBuffs)
                if (buff is SO_PlayerBuff playerBuff)
                    value = statsHandler.ApplyModifier(value, playerBuff.bigKnockbackForce);

            return value;
        }
    }


    public StatsHandler statsHandler;
    public SO_PlayerStats basePlayerStats;
    public List<SO_Buff> activeBuffs = new List<SO_Buff>();

    private void Start()
    {
        statsHandler = GetComponent<StatsHandler>();
    }
}
