using UnityEngine;
using UnityEngine.InputSystem;

public class Abilities : MonoBehaviour
{
    public MonoBehaviour[] abilities = new MonoBehaviour[4];
    [SerializeField] private InputActionReference[] abilityButtons = new InputActionReference[4];

    private void OnEnable()
    {
        for (int i = 0; i < abilityButtons.Length; i++)
        {
            int index = i;
            abilityButtons[i].action.performed += ctx => ActivateAbility(index);
            abilityButtons[i].action.Enable();
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < abilityButtons.Length; i++)
        {
            abilityButtons[i].action.Disable();
        }
    }

    private void ActivateAbility(int index)
    {
        if (index < 0 || index >= abilities.Length)
            return;

        if (abilities[index] is IAbility ability)
        {
            ability.UseAbility();
        }
    }
}
