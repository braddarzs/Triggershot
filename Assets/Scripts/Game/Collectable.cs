using UnityEngine;
using UnityEngine.Rendering;

public class Collectable : MonoBehaviour
{
    [SerializeField] VolumeProfile visualEffects;
    [SerializeField] int visualEffectsPriority;
    [SerializeField] string upgradeType;
    [SerializeField] string collectableID;

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.CompareTag("Player"))
        {
            Events.GameEvents.AddVolume?.Invoke(visualEffects, visualEffectsPriority);
            Events.UpgradeEvents.TriggerUpgrade?.Invoke(upgradeType);

            ES3.Save(collectableID, true);

            if (TryGetComponent<IntelUnlock>(out IntelUnlock intel))
            {
                intel.UnlockIntel();
            }

            Events.GameEvents.CollectableRecieved?.Invoke();

            Destroy(gameObject);
        }
    }
}
