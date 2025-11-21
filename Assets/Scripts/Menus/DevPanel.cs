using UnityEngine;
using UnityEngine.InputSystem;

public class DevPanel : MonoBehaviour
{
    [SerializeField] GameObject devPanel;
    [SerializeField] InputActionReference openAction;

    private void OnEnable()
    {
        openAction.action.performed += (ctx) => Open();
    }

    private void OnDisable()
    {
        openAction.action.performed -= (ctx) => Open();
    }

    public void Godmode()
    {
        HealthComponent playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<HealthComponent>();
        if (playerHealth != null )
        {
            playerHealth.ChangeMaxHealth(999999999);
            playerHealth.ChangeHealth(999999999);
        }
    }

    public void InfiniteDamage()
    {
        GunHandler gunHandler = GameObject.FindGameObjectWithTag("Weapon").GetComponent<GunHandler>();
        gunHandler.damage = 999999;
        gunHandler.shotCooldown = 0.01f;
        gunHandler.shotsInMagazine = 99999999;
        gunHandler.reloadTime = 0.01f;
        gunHandler.automatic = true;
    }

    public void PromptUpgrade()
    {
        Events.UpgradeEvents.TriggerUpgrade?.Invoke("Weapon");
        devPanel.SetActive(false);
    }

    public void TriggerEscape()
    {
        Events.GameEvents.ExitEnabled?.Invoke(9999);
    }

    public void Open()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        devPanel.SetActive(true);
    }

    public void Close()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        devPanel.SetActive(false);
    }
}
