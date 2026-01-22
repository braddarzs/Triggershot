using DG.Tweening;
using System;
using UnityEngine;

public class Supplies : MonoBehaviour
{
    private bool collected = false;
    [SerializeField] AudioClip CollectSound;

    [Header("Animation Settings")]
    [SerializeField] private float spinSpeed = 60f;
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobDuration = 1.5f;

    private void Start()
    {
        Destroy(gameObject, 30f);

        transform.DORotate(new Vector3(0, 0, 360), 360f / spinSpeed, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Incremental);

        Vector3 startPos = transform.position;
        transform.DOMoveY(startPos.y + bobHeight, bobDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }


    private void OnTriggerEnter(Collider other)
    {
        print(other.transform.tag);
        if (other.transform.CompareTag("Player") && !collected)
        {
            Gadget gadget = other.transform.GetComponent<EquipmentHandler>().currentGadget;

            if (gadget.currentGadgetCount < gadget.maxGadgets) gadget.currentGadgetCount++;

            collected = true;

            AudioSource.PlayClipAtPoint(CollectSound, transform.position);

            Destroy(gameObject);
        }
    }
}
