using UnityEngine;

public class LevelSelect : MonoBehaviour
{
    public void LevelSelected(string level)
    {
        print("herewee");
        Events.UIEvents.LevelSelected?.Invoke(level);
    }
    
}
