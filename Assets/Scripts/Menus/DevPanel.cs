using UnityEngine;
using UnityEngine.InputSystem;

public class DevPanel : MonoBehaviour
{
    [SerializeField] GameObject devPanel;
    [SerializeField] InputActionReference openAction;
    [SerializeField] SO_WeaponBuff infiniteDamageBuff;

    private void OnEnable()
    {
        openAction.action.performed += (ctx) => Open();
    }

    private void OnDisable()
    {
        openAction.action.performed -= (ctx) => Open();
    }

    public void UnlockAll()
    {
        ES3.Save<bool>("Intel_Collectable_2", true);
        ES3.Save<bool>("Intel_Mall", true);
        ES3.Save<bool>("Intel_Endless", true);
        ES3.Save<bool>("Intel_Collectable_3", true);
        ES3.Save<bool>("Intel_Collectable_4", true);
        ES3.Save<bool>("Intel_Tutorial", true);
    }

    public void WipeData()
    {
        string[] keys = ES3.GetKeys();

        foreach (string key in keys)
        {
            ES3.DeleteKey(key);
        }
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
        WeaponHandler weaponHandler = GameObject.FindGameObjectWithTag("Weapon").GetComponent<WeaponHandler>();

        infiniteDamageState = !infiniteDamageState;
        
        if(!infiniteDamageState)
        {
            weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs,infiniteDamageBuff);
        }
        else
        {
            weaponHandler.statsHandler.RemoveBuff(weaponHandler.activeBuffs,infiniteDamageBuff);
        }
        
    }

    public void PromptUpgrade()
    {
        Events.UpgradeEvents.TriggerUpgrade?.Invoke("Random");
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
