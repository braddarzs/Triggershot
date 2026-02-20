using UnityEngine;
using UnityEngine.InputSystem;

public class GunSwitch : MonoBehaviour
{
    private int currentWeapon = 1;
    [SerializeField] Transform gunHolster;
    [SerializeField] Transform gunAnchor;
    [SerializeField] GameObject primaryWeapon;
    [SerializeField] GameObject secondaryWeapon;
    public GameObject currentWeaponObject;
    public InputActionReference MainWeaponAction;
    public InputActionReference SecondaryWeaponAction;

    private void OnEnable()
    {
        MainWeaponAction.action.performed += EquipMainWeapon;
        SecondaryWeaponAction.action.performed += EquipSecondaryWeapon;
    }
    private void OnDisable()
    {
        MainWeaponAction.action.performed -= EquipMainWeapon;
        SecondaryWeaponAction.action.performed -= EquipSecondaryWeapon;
    }

    private void EquipMainWeapon(InputAction.CallbackContext ctx)
    {
        if(currentWeapon == 2)
        {
            currentWeapon = 1;
            EquipWeapon(primaryWeapon);
        }
    }

    private void EquipSecondaryWeapon(InputAction.CallbackContext ctx)
    {
        if (currentWeapon == 1)
        {
            currentWeapon = 2;
            EquipWeapon(secondaryWeapon);
        }
    }

    private void EquipWeapon(GameObject weapon)
    {
        currentWeaponObject.transform.parent = gunHolster;
        currentWeaponObject.transform.position = gunHolster.position;
        currentWeaponObject.GetComponent<GunHandler>().state = GunHandler.GunState.Holstered;
        currentWeaponObject = weapon;
        weapon.transform.parent = gunAnchor;
        weapon.transform.position = gunAnchor.position;

        GunHandler nextWeapon = weapon.GetComponent<GunHandler>();
        nextWeapon.state = GunHandler.GunState.Idle;

       // Events.PlayerEvents.UpdateBullets?.Invoke(nextWeapon.shotsInMagazine,nextWeapon.magazineSize);
    }
}
