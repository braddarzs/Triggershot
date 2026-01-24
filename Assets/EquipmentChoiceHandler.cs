using System.Collections;
using UnityEngine;

public class EquipmentChoiceHandler : MonoBehaviour
{
    [SerializeField] EquipmentChoice[] equipmentChoices;

    public void EquipmentSelected(EquipmentChoice equipmentClicked)
    {
        if (equipmentClicked.rotationRoutine != null) return;

        foreach (EquipmentChoice equipmentChoice in equipmentChoices)
        {
            if (equipmentChoice == equipmentClicked) continue;

            equipmentChoice.EquipmentUnselected();
        }
       
        equipmentClicked.EquipmentSelected();
    }



}
