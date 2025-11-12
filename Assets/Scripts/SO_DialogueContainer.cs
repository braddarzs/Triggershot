using UnityEngine;

[CreateAssetMenu(fileName = "SO_DialogueContainer", menuName = "Scriptable Objects/SO_DialogueContainer")]
public class SO_DialogueContainer : ScriptableObject
{
    public SO_BrainDialogue[] brainDialogues;

    public SO_BrainDialogue GetBrainDialogueByID(string ID)
    {
        foreach(SO_BrainDialogue brainDialogue in brainDialogues)
        {
            if(brainDialogue.dialogueID == ID)
            {
                return brainDialogue;
            }
        }
        return null;
    }
}
