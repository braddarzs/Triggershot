using UnityEngine;

public class SelectScreenManager : MonoBehaviour
{
    public string sceneToLoad;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
