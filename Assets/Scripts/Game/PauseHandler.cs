using UnityEngine;

public class PauseHandler : MonoBehaviour
{
    public MonoBehaviour[] scriptsToPause;

    private void OnEnable()
    {
        Events.GameEvents.GamePaused += PauseScripts;
        Events.GameEvents.GameResumed += UnpauseScripts;
    }

    private void OnDisable()
    {
        Events.GameEvents.GamePaused -= PauseScripts;
        Events.GameEvents.GameResumed -= UnpauseScripts;
    }

    private void PauseScripts()
    {
        foreach(MonoBehaviour script in scriptsToPause)
        {
            script.enabled = false;
        }
    }

    private void UnpauseScripts()
    {
        foreach (MonoBehaviour script in scriptsToPause)
        {
            script.enabled = true;
        }
    }

}
