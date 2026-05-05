using UnityEngine;

[CreateAssetMenu(fileName = "SelectScreenSO", menuName = "UI/SelectScreen")]
public class SelectScreenSO : ScriptableObject
{
    public string stageName;
    public string stageDescription;
    public string bestTimeId;
    public string bestWaveId;
    public int collectableCount;
    public string collectableId;
}
