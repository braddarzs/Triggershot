using UnityEngine;

public class GadgetSpawner : MonoBehaviour
{
    public GameObject gadgetPrefab;
    public GadgetLocation[] gadgetLocations = null;

    GameObject currentGadget = null;

    private void OnEnable()
    {
        Events.UpgradeEvents.SpawnGadget += SpawnGadget;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.SpawnGadget -= SpawnGadget;
    }

    private void SpawnGadget()
    {
        if (currentGadget != null) return;
        int randomIndex = Random.Range(0, gadgetLocations.Length);
        GadgetLocation chosenLocation = gadgetLocations[randomIndex];
        Events.UpgradeEvents.GadgetSpawned?.Invoke(chosenLocation.location);
        currentGadget = Instantiate(gadgetPrefab, chosenLocation.transform.position, chosenLocation.transform.rotation);
    }

}
