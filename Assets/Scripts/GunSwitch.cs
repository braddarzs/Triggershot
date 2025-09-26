using UnityEngine;
using UnityEngine.InputSystem;

public class GunSwitch : MonoBehaviour
{

    [SerializeField] Transform weaponAnchor;
    private int currentWeapon = 1;
    public GameObject currentWeaponObject;
    public InputActionReference MainWeaponAction;
    public InputActionReference SecondaryWeaponAction;

    public GameObject mainWeapon;
    public GameObject secondaryWeapon;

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
            EquipWeapon(mainWeapon);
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
        GameObject gun = Instantiate(weapon);
        gun.transform.SetParent(weaponAnchor.transform);
        gun.transform.localPosition = Vector3.zero;
        gun.transform.localRotation = Quaternion.identity;
        Destroy(currentWeaponObject);
        currentWeaponObject = gun;
    }
}
