using UnityEngine;

public class StatsTracker : MonoBehaviour
{
    public float timeInLevel = 0f;
    public int collectiblesUnlocked = 0;

    private void OnEnable()
    {
        Events.GameEvents.PlayerExit += StopTracking;
        Events.GameEvents.CollectableRecieved += AddCollectable;
    }

    private void OnDisable()
    {
        Events.GameEvents.PlayerExit -= StopTracking;
        Events.GameEvents.CollectableRecieved -= AddCollectable;
    }
    private void Update()
    {
        timeInLevel += Time.deltaTime;
    }

    private void AddCollectable()
    {
        collectiblesUnlocked++;
    }

    private void StopTracking()
    {
        float bestTime = ES3.Load("C1_BestTime",99999f);
        int bestCollectables = ES3.Load("C1_BestCollectables", 0);

        if(timeInLevel < bestTime)
        {
            ES3.Save("C1_BestTime", timeInLevel);
        }
        if(collectiblesUnlocked > bestCollectables)
        {
            ES3.Save("C1_BestCollectables", collectiblesUnlocked);
        }
    }
}
