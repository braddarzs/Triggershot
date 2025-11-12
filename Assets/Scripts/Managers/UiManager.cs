using UnityEngine;
using UnityEngine.InputSystem;

public class UiManager : MonoBehaviour
{
    public InputActionReference EscapeAction;
    private GameObject menuOpen;

    private void OnEnable()
    {
        Events.UIEvents.ActivateMenu += ActivateMenu;
        Events.UIEvents.CloseMenu += CloseMenu;
    }

    private void OnDisable()
    {
        Events.UIEvents.ActivateMenu -= ActivateMenu;
        Events.UIEvents.CloseMenu -= CloseMenu;
    }

    private bool ActivateMenu(GameObject menu)
    {
        if (menuOpen != null) return false;
        
        menuOpen = menu;

        return true;
    }

    private void CloseMenu()
    {
        if(menuOpen == null) return;
        menuOpen = null;
    }
}
