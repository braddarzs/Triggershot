using UnityEngine;

public class LevelSelect : MonoBehaviour
{
    public void LevelSelected(string level)
    {
        Events.UiEvents.LevelSelected?.Invoke(level);
    }
    
}
