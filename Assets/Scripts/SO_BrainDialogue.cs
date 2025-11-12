using UnityEngine;

[CreateAssetMenu(fileName = "SO_BrainDialogue", menuName = "Scriptable Objects/SO_BrainDialogue")]
public class SO_BrainDialogue : ScriptableObject
{
    public string dialogueFile;
    public string dialogueID;
    public bool pauseGame;
    public bool interruptable;
}
