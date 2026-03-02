using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AbilityPanel : MonoBehaviour
{
    private Sprite onCooldownSprite;
    private Sprite defaultSprite;
    [SerializeField] Image abilityIcon;

    public bool hasAbility;

    public void Init(SO_AbilityData abilityData)
    {
        defaultSprite = abilityData.defaultSprite;
        onCooldownSprite = abilityData.onCooldownSprite;
        hasAbility = true;

        abilityIcon.sprite = defaultSprite;
        abilityIcon.enabled = true;
    }

    public void StartCooldown(float duration)
    {
        StartCoroutine(AbilityCooldown(duration));
    }

    private IEnumerator AbilityCooldown(float duration)
    {
        abilityIcon.sprite = onCooldownSprite;
        yield return new WaitForSeconds(duration);
        abilityIcon.sprite = defaultSprite;
    }
}
