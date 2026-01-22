using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponLoad : MonoBehaviour
{
    public WeaponID[] weaponIDs;
    public GadgetID[] gadgetIDs;
    [SerializeField] Transform weaponAnchor;

    private void Awake()
    {
        int selectedWeaponID = ES3.Load<int>("WeaponID", 1);
        int selectedGadgetID = ES3.Load<int>("GadgetID", 3);

        foreach (WeaponID weaponID in weaponIDs)
        {
            if(weaponID.ID == selectedWeaponID)
            {
                GameObject instantiatedGun = Instantiate(weaponID.gameObject, weaponAnchor.transform.position, Quaternion.identity, weaponAnchor);
                instantiatedGun.SetActive(true);
                GetComponent<EquipmentHandler>().currentGun = instantiatedGun.GetComponent<GunHandler>();
            }
        }

        foreach (GadgetID gadgetID in gadgetIDs)
        {
            if (gadgetID.ID == selectedGadgetID)
            {
                GameObject instantiatedGadget = Instantiate(gadgetID.gameObject, weaponAnchor.transform.position, Quaternion.identity, weaponAnchor);
                instantiatedGadget.SetActive(false);
                GetComponent<EquipmentHandler>().currentGadget = instantiatedGadget.GetComponent<Gadget>();
            }
        }
    }


}
