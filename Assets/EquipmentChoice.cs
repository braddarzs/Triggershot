using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentChoice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Rotation Values")]
    [SerializeField] Quaternion defaultRotation;
    [SerializeField] Quaternion secondRotation;
    [SerializeField] float timeBetweenRotation;

    [Header("References")]
    [SerializeField] Transform equipmentImage;
    [SerializeField] Image backgroundImage;

    [HideInInspector]
    public Coroutine rotationRoutine;

    private bool selected = false;

    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }


    public void EquipmentSelected()
    {
        selected = true;
        backgroundImage.color = new Color(backgroundImage.color.r,backgroundImage.color.g,backgroundImage.color.b,1f);
        rotationRoutine = StartCoroutine(RotationRoutine());
    }

    public void EquipmentUnselected()
    {
        selected = false;
        backgroundImage.color = new Color(backgroundImage.color.r, backgroundImage.color.g, backgroundImage.color.b, 0f);
        equipmentImage.rotation = defaultRotation;
        if (rotationRoutine != null)
        {
            StopCoroutine(rotationRoutine);
            rotationRoutine = null;
        }
    }

    private IEnumerator RotationRoutine()
    {
        //Keeps rotation on a global clock to sync animation
        float period = timeBetweenRotation * 2f;
        float t = Time.time % period;

        //Waits until its back to first rotation
        while (t < timeBetweenRotation)
        {
            t = Time.time % period;
            yield return null;
        }

        while (true)
        {
            t = Time.time % period;

            equipmentImage.rotation =
                t < timeBetweenRotation ? secondRotation : defaultRotation;

            yield return null;
        }
    }

}
