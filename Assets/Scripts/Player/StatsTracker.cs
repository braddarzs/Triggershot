using UnityEngine;

public class StatsTracker : MonoBehaviour
{
    public float timeInLevel = 0f;
    public int collectiblesUnlocked = 0;

    private void OnEnable()
    {
        Events.GameEvents.PlayerExit += StopTracking;
    }

    private void OnDisable()
    {
        Events.GameEvents.PlayerExit -= StopTracking;
    }
    private void Update()
    {
        timeInLevel += Time.deltaTime;
    }

    private void StopTracking()
    {
        float bestTime = ES3.Load("C1_BestTime",99999f);

        if(timeInLevel < bestTime)
        {
            ES3.Save("C1_BestTime", timeInLevel);
        }
    }
}
