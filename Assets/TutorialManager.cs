using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialManager : MonoBehaviour
{
    public InputActionReference lookAction;
    public InputActionReference moveAction;
    public InputActionReference jumpAction;
    public InputActionReference slideAction;
    public InputActionReference dashAction;

    public SO_DialogueContainer tutorialDialogue;
    public GameObject player;
    private void Start()
    {
        StartCoroutine(BeginSequence());
    }

    private void OnEnable()
    {
        lookAction.action.Enable();
        moveAction.action.Enable();
        jumpAction.action.Enable();
        slideAction.action.Enable();
        dashAction.action.Enable();
    }

    private void OnDisable()
    {
        lookAction.action.Disable();
        moveAction.action.Disable();
        jumpAction.action.Disable();
        slideAction.action.Disable();
        dashAction.action.Disable();
    }

    private IEnumerator BeginSequence()
    {
        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("WakeUp"));

        yield return new WaitForSeconds(6f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Look"));

        yield return new WaitForSeconds(2f);

        player.GetComponent<Look>().enabled = true;

        yield return StartCoroutine(WaitForVector2Input(lookAction));

        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Move"));

        yield return new WaitForSeconds(2f);

        player.GetComponent<Move>().enabled = true;

        yield return StartCoroutine(WaitForVector2Input(moveAction));
    }

    private IEnumerator WaitForVector2Input(InputActionReference inputAction)
    {
        bool hasUsedInput = false;
        while (!hasUsedInput)
        {
            Vector2 inputValue = inputAction.action.ReadValue<Vector2>();
            if (inputValue.sqrMagnitude > 0.1f)
            {
                hasUsedInput = true;
            }

            yield return null;
        }
    }
}
