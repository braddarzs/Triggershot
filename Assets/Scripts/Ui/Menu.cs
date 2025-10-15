using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
    public bool menuOpen = false;
    public GameObject mainCanvas;

    public virtual void OpenMenu(InputAction.CallbackContext ctx)
    {
        if (Events.UiEvents.ActivateMenu?.Invoke(mainCanvas) == true && !menuOpen)
        {
            menuOpen = true;
            mainCanvas.SetActive(true);
            OnOpen();
        }
        else if(menuOpen)
        {
            Events.UiEvents.CloseMenu?.Invoke();
            menuOpen = false;
            mainCanvas.SetActive(false);
            OnClose();
        }
    }

    public virtual void OnOpen()
    {

    }

    public virtual void OnClose()
    {

    }
}
