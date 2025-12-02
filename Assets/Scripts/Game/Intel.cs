using DG.Tweening;
using UnityEngine;

public class Intel : MonoBehaviour
{
    private bool collected = false;
    public int intelAmount;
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
        if(other.transform.CompareTag("Player") && !collected)
        {

            other.transform.GetComponent<HealthComponent>().ChangeHealth(5);

            collected = true;

            Events.PlayerEvents.IncrementIntel?.Invoke(intelAmount);

            AudioSource.PlayClipAtPoint(CollectSound, transform.position);

            Destroy(gameObject);
        }
    }
}
