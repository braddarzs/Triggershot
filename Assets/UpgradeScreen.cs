using UnityEngine;

public class UpgradeScreen : Menu
{

    [SerializeField] UpgradePanel[] upgradeChoicesPanel;

    public override void OnOpen()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Events.GameEvents.GamePaused?.Invoke();
    }

    public override void OnClose()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Events.GameEvents.GameResumed?.Invoke();
    }

    public void SetupUpgrades(SO_UpgradeData[] upgrades)
    {
        for(int i = 0; i < upgradeChoicesPanel.Length; i++)
        {
            upgradeChoicesPanel[i].SetupPanel(upgrades[i]);
        }
    }


}
