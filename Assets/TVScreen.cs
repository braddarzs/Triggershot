using Lofelt.NiceVibrations;
using UnityEngine;

public class TVScreen : MonoBehaviour
{
    [SerializeField] private Renderer screenRenderer;

    void Start()
    {
        TVStaticManager tvStaticMananger = Events.GameEvents.GetTVManager?.Invoke();
        RenderTexture randomChannel = tvStaticMananger.GetRandomChannel();
        screenRenderer.material.mainTexture = randomChannel;
    }
}