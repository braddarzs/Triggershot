using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PostProcessingManager : MonoBehaviour
{
    [SerializeField] GameObject volumePrefab;
    public List<Volume> volumes = new List<Volume>();

    private const string EffectsKey = "EffectsEnabled";
    private void OnEnable()
    {
        Events.GameEvents.AddVolume += AddVolume;
    }

    private void OnDisable()
    {
        Events.GameEvents.AddVolume -= AddVolume;
    }


    private void AddVolume(VolumeProfile volumeProfile,int priority)
    {
        GameObject volumeObject = Instantiate(volumePrefab);
        Volume volume = volumeObject.GetComponent<Volume>();
        volume.profile = volumeProfile;
        volume.priority = priority;
        volumeObject.transform.parent = transform;
        volumeObject.transform.position = new Vector3(0, 0, 0);

        volumes.Add(volume);
        volume.enabled = ES3.Load<bool>(EffectsKey, true);
    }
}
