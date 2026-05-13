using DG.Tweening;
using MoreMountains.Feedbacks;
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

    [Header("Hover Values")]
    [SerializeField] float hoverScale = 1.1f;
    [SerializeField] float hoverDuration = 0.15f;
    Vector3 defaultHoverScale;
    Tween hoverTween;


    [Header("References")]
    [SerializeField] Transform equipmentImage;
    [SerializeField] Image backgroundImage;
    [SerializeField] MMF_Player hoverEnterFeedback;

    [HideInInspector]
    public Coroutine rotationRoutine;

    private bool selected = false;

    private void Start()
    {
        defaultHoverScale = transform.localScale;
    }

    private void OnDisable()
    {
        EquipmentUnselected();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (selected) return;
        hoverEnterFeedback.PlayFeedbacks();
        hoverTween?.Kill();
        hoverTween = transform.DOScale(defaultHoverScale * hoverScale, hoverDuration).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverTween?.Kill();
        hoverTween = transform.DOScale(defaultHoverScale, hoverDuration).SetEase(Ease.OutQuad).SetUpdate(true);
    }


    public void EquipmentSelected()
    {
        selected = true;
        backgroundImage.color = new Color(backgroundImage.color.r,backgroundImage.color.g,backgroundImage.color.b,1f);
        rotationRoutine = StartCoroutine(RotationRoutine());

        OnPointerExit(null);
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
