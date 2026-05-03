using UnityEngine;

public class TVStaticManager : MonoBehaviour
{

    public RenderTexture[] channels;

    private void OnEnable()
    {
        Events.GameEvents.GetTVManager += () => this;
    }

    private void OnDisable()
    {
        Events.GameEvents.GetTVManager -= () => this;
    }


    public RenderTexture GetRandomChannel()
    {
        int index = Random.Range(0, channels.Length);
        return channels[index];
    }
}
