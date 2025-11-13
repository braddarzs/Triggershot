using UnityEngine;

public class InititizeScene : MonoBehaviour
{
    [SerializeField] bool unfreezeGame;

    [SerializeField] bool unlockCursor;


    private void Awake()
    {
        if(unfreezeGame)
        {
            Time.timeScale = 1.0f;
        }

        if(unlockCursor)
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
