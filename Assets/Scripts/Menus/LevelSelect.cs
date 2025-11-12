using UnityEngine;

public class LevelSelect : MonoBehaviour
{
    public void LevelSelected(string level)
    {
        Events.UIEvents.LevelSelected?.Invoke(level);
    }
    
}
