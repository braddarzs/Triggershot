using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsHandler : MonoBehaviour
{
    public void ApplyBuff(List<SO_Buff> activeBuffs,SO_Buff buff)
    {
        activeBuffs.Add(buff);

        if (buff.temporaryDuration > 0)
        {
            StartCoroutine(RemoveBuffAfterDuration(activeBuffs, buff, buff.temporaryDuration));
        }
    }

    public void RemoveBuff(List<SO_Buff> activeBuffs, SO_Buff buff)
    {
        activeBuffs.Remove(buff);
    }

    private IEnumerator RemoveBuffAfterDuration(List<SO_Buff> activeBuffs, SO_Buff buff, float duration)
    {
        yield return new WaitForSeconds(duration);
        activeBuffs.Remove(buff);
    }

    public float ApplyModifier(float current, StatModifier<float> mod)
    {
        if (mod == null || !mod.toChange)
            return current;

        switch (mod.type)
        {
            case StatModType.Additive:
                return current + mod.value;

            case StatModType.Multiplicative:
                return current * mod.value;

            case StatModType.Set:
                return mod.value;

            default:
                return current;
        }
    }
    public Vector2 ApplyModifier(Vector2 current, StatModifier<Vector2> mod)
    {
        if (mod == null || !mod.toChange)
            return current;

        switch (mod.type)
        {
            case StatModType.Additive:
                return current + mod.value;

            case StatModType.Multiplicative:
                return Vector2.Scale(current, mod.value);

            case StatModType.Set:
                return mod.value;

            default:
                return current;
        }
    }
}
