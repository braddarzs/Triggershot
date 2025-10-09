using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PostProcessingManager : MonoBehaviour
{
    [SerializeField] GameObject volumePrefab;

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
        List<Volume> volumes = new List<Volume>();

        GameObject volumeObject = Instantiate(volumePrefab);
        volumeObject.GetComponent<Volume>().profile = volumeProfile;
        volumeObject.GetComponent<Volume>().priority = priority;
        volumeObject.transform.parent = transform;
        volumeObject.transform.position = new Vector3(0, 0, 0);

        foreach (Transform child in transform)
        {
            volumes.Add(child.gameObject.GetComponent<Volume>());
        }

    }
}
