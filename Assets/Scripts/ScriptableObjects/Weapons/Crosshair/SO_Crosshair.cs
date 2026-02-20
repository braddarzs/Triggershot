using UnityEngine;

[CreateAssetMenu(fileName = "SO_Crosshair", menuName = "Scriptable Objects/SO_Crosshair")]
public class SO_Crosshair : ScriptableObject
{
    public Color crosshairColour;
    public Sprite crosshairSprite;
    public float baseCrosshairSize;
    public float maxCrosshairSize;
    public float crosshairGrowthSpeed;
    public float crosshairShrinkSpeed;

}
