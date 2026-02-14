using System.Collections;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class DOT : MonoBehaviour
{
    public void InitBleed(int damagePerTick, float timePerTick,float totalTime)
    {
        if(TryGetComponent<HealthComponent>(out HealthComponent healthComponent))
        {
            StartCoroutine(BleedRoutine(healthComponent,damagePerTick,timePerTick,totalTime));
        }
        
    }

    private IEnumerator BleedRoutine(HealthComponent healthComponent, int damagePerTick, float timePerTick, float totalTime)
    {
        float timeLeft = totalTime;
        float timeToNextTick = timePerTick;

        while(timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timeToNextTick -= Time.deltaTime;

            if(timeToNextTick <= 0)
            {
                healthComponent.ChangeHealth(-damagePerTick);
                timeToNextTick = timePerTick;
            }
            yield return null;
        }
    }
}
