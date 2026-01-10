using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;

public class GlitchEnemy : MonoBehaviour
{
    public float damageCooldown;
    public int damage;
    private bool damageOnCooldown = false;
    [SerializeField] MMF_Player glitchFeedback;

    private void Start()
    {
        glitchFeedback.PlayFeedbacks();
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && !damageOnCooldown)
        {
            other.gameObject.GetComponent<HealthComponent>().ChangeHealth(-damage,transform.position);
            StartCoroutine(Cooldown());
        }
    }

    private IEnumerator Cooldown()
    {
        damageOnCooldown = true;
        yield return new WaitForSeconds(damageCooldown);
        damageOnCooldown = false;
    }
}
