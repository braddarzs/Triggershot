using UnityEngine;
using UnityEngine.InputSystem;

public class EquipmentHandler : MonoBehaviour
{
    [Header("Equipment References")]
    public GunHandler currentGun;
    public GameObject currentKnife;
    public Gadget currentGadget;
    public GameObject currentEquipped;

    [Header("Input References")]
    public InputActionReference gunEquip;
    public InputActionReference gadgetEquip;
    public InputActionReference knifeEquip;


    [SerializeField] Transform holster; 
    [SerializeField] Transform anchor;


    private void OnEnable()
    {
        gunEquip.action.performed += OnGunEquip;
        gadgetEquip.action.performed += OnGadgetEquip;
        //knifeEquip.action.performed += OnKnifeEquip;
    }

    private void OnDisable()
    {
        gunEquip.action.performed -= OnGunEquip;
        gadgetEquip.action.performed -= OnGadgetEquip;
        //knifeEquip.action.performed -= OnKnifeEquip;
    }

    private void Start()
    {
        if(currentGun != null)
        {
            currentEquipped = currentGun.gameObject;
        }
        else if(currentKnife != null) 
        {
            currentEquipped = currentKnife.gameObject;
        }
    }


    private void OnGunEquip(InputAction.CallbackContext ctx)
    {
        print("here");
        if (currentGun == null) return;
        UnequipEquipment();
        EquipEquipment(currentGun.gameObject);
        currentGun.state = GunHandler.GunState.Idle;
    }

    private void OnKnifeEquip(InputAction.CallbackContext ctx)
    {
        if (currentKnife == null) return;
        UnequipEquipment();
        EquipEquipment(currentKnife);
    }
    private void OnGadgetEquip(InputAction.CallbackContext ctx)
    {
        print("here1");
        if (currentGadget == null) return;
        print("here2");
        UnequipEquipment();
        EquipEquipment(currentGadget.gameObject);
    }

    private void UnequipEquipment()
    {
        if (currentEquipped != null)
        {
            if(currentEquipped == currentGun.gameObject)
            {
                currentGun.state = GunHandler.GunState.Holstered;
            }
            else if(currentEquipped == currentGadget.gameObject)
            {
                currentGadget.state = Gadget.GadgetState.Holstered;
            }

            
            
            currentEquipped.transform.parent = holster.transform;
            currentEquipped.transform.localPosition = holster.transform.localPosition;
        }
        //animation in future
    }

    private void EquipEquipment(GameObject equipmentToEquip)
    {
        if (equipmentToEquip == currentGun.gameObject)
        {
            currentGun.state = GunHandler.GunState.Idle;
        }
        else if (equipmentToEquip == currentGadget.gameObject)
        {
            currentGadget.state = Gadget.GadgetState.Idle;
        }

        equipmentToEquip.gameObject.transform.parent = anchor.transform;
        currentEquipped = equipmentToEquip;
        //animation in future
    }
}
