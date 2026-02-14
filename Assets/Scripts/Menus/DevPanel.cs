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

    private bool godmodeState = true;
    public void Godmode()
    {
        HealthComponent playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<HealthComponent>();
        if (playerHealth == null) return;

        godmodeState = !godmodeState;

        if(!godmodeState)
        {
            playerHealth.ChangeMaxHealth(100000);
            playerHealth.ChangeHealth(100000);

        }
        else
        {
            playerHealth.ChangeMaxHealth(-100000);
            playerHealth.ChangeHealth(-100000);
        }

    }

    private bool infiniteDamageState = true;
    private bool automaticGun = true;
    public void InfiniteDamage()
    {
        GunHandler gunHandler = GameObject.FindGameObjectWithTag("Weapon").GetComponent<GunHandler>();
        BulletHandler bulletHandler = GameObject.FindGameObjectWithTag("Weapon").GetComponent<BulletHandler>();

        infiniteDamageState = !infiniteDamageState;

        if(!infiniteDamageState)
        {
            bulletHandler.baseDamage += 999999;
            gunHandler.shotCooldown -= 99f;
            gunHandler.magazineSize += 99999999;
            gunHandler.reloadTime -= 99f;
            if (!gunHandler.automatic)
            {
                automaticGun = false;
                gunHandler.automatic = true;
            }
        }
        else
        {
            bulletHandler.baseDamage -= 999999;
            gunHandler.shotCooldown += 99f;
            gunHandler.magazineSize -= 99999999;
            gunHandler.shotsInMagazine = gunHandler.magazineSize;
            gunHandler.reloadTime += 99f;
            if (!automaticGun)
            {
                gunHandler.automatic = false;
            }
        }
    }

    public void PromptUpgrade()
    {
        Events.UpgradeEvents.TriggerUpgrade?.Invoke("Player");
        devPanel.SetActive(false);
    }

    public void TriggerEscape()
    {
        Events.GameEvents.ExitEnabled?.Invoke(1);
    }

    public void WipeRooms()
    {
        GameObject[] rooms = GameObject.FindGameObjectsWithTag("Room");
        foreach (GameObject roomObject in rooms)
        {
            if (roomObject.TryGetComponent<Room>(out Room room))
            {
                room.WipeRoom();
            }
        }
    }


    public void Open()
    {
        Events.GameEvents.GamePaused?.Invoke();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        devPanel.SetActive(true);
    }

    public void Close()
    {
        Events.GameEvents.GameResumed?.Invoke();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        devPanel.SetActive(false);
    }
}
