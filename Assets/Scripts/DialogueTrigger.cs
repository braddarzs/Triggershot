using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{

    [SerializeField] string dialogueFile;
    [SerializeField] string dialogueID;

    SO_BrainDialogue dialogueSettings;

    private bool triggerable = true;
    private void OnTriggerEnter(Collider other)
    {
        if (!triggerable) return;

        dialogueSettings = new SO_BrainDialogue();
        dialogueSettings.dialogueFile = dialogueFile;
        dialogueSettings.dialogueID = dialogueID;

        if(other.transform.CompareTag("Player"))
        {
            triggerable = false;
            Events.UIEvents.StartDialogue?.Invoke(dialogueSettings);
        }
    }
}
