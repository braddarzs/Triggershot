using UnityEngine;

public class IntelUnlock : MonoBehaviour
{
    public string unlockId;

    public void UnlockIntel()
    {
        if(ES3.Load<bool>(unlockId,false) == false)
        {
            ES3.Save<bool>(unlockId, true);
            Events.GameEvents.IntelCollected?.Invoke();
        }
    }
}
