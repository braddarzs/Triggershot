using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
    public bool menuOpen = false;
    public GameObject mainCanvas;


    public virtual void OpenMenuCtx(InputAction.CallbackContext ctx)
    {
        OpenMenu();
    }

    public virtual void OpenMenu()
    {
        if (Events.UIEvents.ActivateMenu?.Invoke(mainCanvas) == true && !menuOpen)
        {
            menuOpen = true;
            mainCanvas.SetActive(true);
            OnOpen();
        }
        else if(menuOpen)
        {
            Events.UIEvents.CloseMenu?.Invoke();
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
