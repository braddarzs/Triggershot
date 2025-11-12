using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponLoad : MonoBehaviour
{
    public WeaponID[] weaponIDs;
    [SerializeField] Transform weaponAnchor;

    private void Start()
    {
        int selectedWeaponID = ES3.Load<int>("WeaponID", 1);


        foreach (WeaponID weaponID in weaponIDs)
        {
            if(weaponID.ID == selectedWeaponID)
            {
                SpawnWeapon(weaponID.gameObject);
            }
        }
    }

    private void SpawnWeapon(GameObject weapon)
    {
        Instantiate(weapon,weaponAnchor.transform.position,Quaternion.identity, weaponAnchor);
    }

}
