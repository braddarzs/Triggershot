using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    public InputActionReference lookAction;
    public InputActionReference moveAction;
    public InputActionReference jumpAction;
    public InputActionReference slideAction;
    public InputActionReference dashAction;
    public InputActionReference shootAction;
    public InputActionReference gadgetAction;

    public SO_DialogueContainer tutorialDialogue;
    public GameObject player;
    public GameObject weapon;
    public GameObject enemy;
    public GameObject fireratePickup;
    public GameObject healthPickup;

    [SerializeField] Transform abilitiesParent;
    [SerializeField] GadgetID gadgetID;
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
        shootAction.action.Enable();
        gadgetAction.action.Enable();
    }

    private void OnDisable()
    {
        lookAction.action.Disable();
        moveAction.action.Disable();
        jumpAction.action.Disable();
        slideAction.action.Disable();
        dashAction.action.Disable();
        shootAction.action.Disable();
        gadgetAction.action.Disable();

    }

    private IEnumerator BeginSequence()
    {
        yield return new WaitForSeconds(1f);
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
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Jump"));
        yield return new WaitForSeconds(2f);
        player.GetComponent<Jump>().enabled = true;
        yield return StartCoroutine(WaitForButtonInput(jumpAction));
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Dash"));
        yield return new WaitForSeconds(2f);
        player.GetComponent<Dash>().enabled = true;
        yield return StartCoroutine(WaitForButtonInput(dashAction));
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Slide"));
        yield return new WaitForSeconds(2f);
        player.GetComponent<Slide>().enabled = true;
        yield return StartCoroutine(WaitForButtonInput(slideAction));
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("PlayerUpgrade"));
        yield return new WaitForSeconds(10f);
        Events.UpgradeEvents.TriggerUpgrade?.Invoke("Player");
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Weapon"));
        yield return new WaitForSeconds(6f);
        weapon.SetActive(true);
        enemy.SetActive(true);
        yield return StartCoroutine(WaitForButtonInput(shootAction));
        yield return new WaitUntil(() => enemy == null);
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("WeaponUpgrade"));
        yield return new WaitForSeconds(10f);
        Events.UpgradeEvents.TriggerUpgrade?.Invoke("Weapon");
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Gadget"));
        yield return new WaitForSeconds(7f);
        GameObject instantiatedGadget = Instantiate(gadgetID.gameObject, abilitiesParent.transform.position, Quaternion.identity, abilitiesParent);
        Gadget gadget = instantiatedGadget.GetComponent<Gadget>();
        Abilities abilitiesScript = abilitiesParent.GetComponent<Abilities>();
        abilitiesScript.AddAbility(0, gadget, gadget.abilityData);
        instantiatedGadget.SetActive(true);
        yield return StartCoroutine(WaitForButtonInput(gadgetAction));
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("GadgetUpgrade"));
        yield return new WaitForSeconds(10f);
        Events.UpgradeEvents.TriggerUpgrade?.Invoke("Gadget");
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Pickup"));
        yield return new WaitForSeconds(10f);
        fireratePickup.SetActive(true);
        healthPickup.SetActive(true);
        yield return StartCoroutine(WaitForPickups());
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("Intel"));
        yield return new WaitForSeconds(10f);
        GetComponent<IntelUnlock>().UnlockIntel();
        yield return new WaitForSeconds(2f);

        Events.UIEvents.StartDialogue?.Invoke(tutorialDialogue.GetBrainDialogueByID("End"));

        yield return new WaitForSeconds(8f);
        SceneManager.LoadScene("Menu");
    }


    private IEnumerator WaitForVector2Input(InputActionReference inputAction)
    {
        bool hasUsedInput = false;
        while (!hasUsedInput)
        {
            Vector2 inputValue = inputAction.action.ReadValue<Vector2>();
            print(inputValue);
            if (inputValue.sqrMagnitude > 0.1f)
            {
                hasUsedInput = true;
            }

            yield return null;
        }
    }

    private IEnumerator WaitForButtonInput(InputActionReference inputAction)
    {
        bool hasUsedInput = false;
        while (!hasUsedInput)
        {
            if (inputAction.action.WasPressedThisFrame())
            {
                hasUsedInput = true;
            }

            yield return null;
        }

    }
    private IEnumerator WaitForPickups()
    {
        while (healthPickup != null && fireratePickup != null)
        {
            yield return null;
        }

    }
}
