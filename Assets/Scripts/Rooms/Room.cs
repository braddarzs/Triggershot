using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class Room : MonoBehaviour
{
    [SerializeField] GameObject spawnpointsParent;
    private List<Spawnpoint> spawnpoints;
    [SerializeField] GameObject[] doors;
    private GameObject player;
    private bool roomTriggered = false;
    private bool roomComplete = false;
    [SerializeField] string upgradeType;
    [SerializeField] VolumeProfile visualEffect;
    [SerializeField] int visualEffectPriority;

    private void Start()
    {
        spawnpoints = new List<Spawnpoint>();
        player = GameObject.FindGameObjectWithTag("Player");
        foreach (Transform child in spawnpointsParent.transform)
        {
            spawnpoints.Add(child.gameObject.GetComponent<Spawnpoint>());
        }
    }

    public virtual void TriggerRoom()
    {
        if (roomTriggered || roomComplete) return;
        LockRoom(true);

        foreach(Spawnpoint spawnpoint in spawnpoints)
        {
            spawnpoint.ActivateSpawnpoint();
        }
        roomTriggered = true;
    }

    public virtual void FinishRoom()
    {
        if(roomComplete) return;
        roomComplete = true;
        LockRoom(false);
        Events.UpgradeEvents.TriggerUpgrade?.Invoke(upgradeType);
        Events.GameEvents.AddVolume?.Invoke(visualEffect,visualEffectPriority);
    }

    public virtual void LockRoom(bool state)
    {
        foreach (GameObject door in doors)
        {
            door.SetActive(state);
        }
    }

    private void Update()
    {
        if(!roomTriggered) return;

        foreach(Spawnpoint spawnpoint in spawnpoints)
        {
            if (!spawnpoint.allEnemiesDefeated) return;
        }

        FinishRoom();
    }
}
