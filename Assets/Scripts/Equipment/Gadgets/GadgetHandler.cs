using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gadget : MonoBehaviour
{
    public int currentGadgetCount;
    public int maxGadgets;

    public float cooldownLength;
    public bool onCooldown;

    [SerializeField] InputActionReference useAction;

    private void OnEnable()
    {
        useAction.action.performed += OnUse;
        useAction.action.Enable();
    }

    private void OnDisable()
    {
        useAction.action.performed -= OnUse;
        useAction.action.Disable();
    }

    private void OnUse(InputAction.CallbackContext ctx)
    {
        Use();
    }

    public virtual void Use()
    {
    }

    public IEnumerator CooldownRoutine()
    {
        onCooldown = true;
        yield return new WaitForSeconds(cooldownLength);
        onCooldown = false;
    }
}
