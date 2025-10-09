using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] HealthComponent healthComponent;
    [SerializeField] GameObject intelPrefab;
    [SerializeField] float intelChance;
    [SerializeField] int intelReward;
    [SerializeField] AudioClip deathClip;
    private void OnEnable()
    {
        healthComponent.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        healthComponent.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        float roll = Random.Range(0f, 1f);
        if(roll  <= intelChance)
        {
            GameObject intel = Instantiate(intelPrefab);
            intel.GetComponent<Intel>().intelAmount = intelReward;
            intel.transform.position = gameObject.transform.position;
        }
        Events.SoundEvents.PlaySound?.Invoke(deathClip, gameObject,gameObject.transform.position, false, 1f, 1f, 1.2f);
        Events.EnemyEvents.EnemyDeath?.Invoke();
        Destroy(gameObject);
    }
}
