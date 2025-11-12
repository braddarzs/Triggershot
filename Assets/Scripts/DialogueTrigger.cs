using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{

    [SerializeField] SO_BrainDialogue brainDialogue;
    private bool triggerable = true;
    private void OnTriggerEnter(Collider other)
    {
        if (!triggerable) return;

        if(other.transform.CompareTag("Player"))
        {
            triggerable = false;
            Events.UIEvents.StartDialogue?.Invoke(brainDialogue);
        }
    }
}
