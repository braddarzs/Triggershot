using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class Room : MonoBehaviour
{
    [SerializeField] GameObject[] doors;
    private GameObject player;
    private bool roomTriggered = false;
    private bool enemysSpawned = false;
    private bool roomComplete = false;

    public bool triggerReward = true;
    [SerializeField] string upgradeType;
    [SerializeField] VolumeProfile visualEffect;
    [SerializeField] int visualEffectPriority;

    private Transform enemiesParent;
    private Transform mainEnemiesParent;
    [HideInInspector]
    public Transform escapeEnemiesParent;
    private Transform onEscapeParent;
    private Transform onRoomCompleteParent;

    //TEMP
    [SerializeField] bool finalRoom = false;
    [SerializeField] GameObject safe;


    private void OnEnable()
    {
        Events.GameEvents.ExitEnabled += OnEscapeSequence;
    }


    private void OnDisable()
    {
        Events.GameEvents.ExitEnabled -= OnEscapeSequence;
    }

    private void Start()
    {
        enemiesParent = transform.Find("Enemies");
        onEscapeParent = transform.Find("OnEscape");
        onRoomCompleteParent = transform.Find("OnComplete");

        if (enemiesParent != null ) {
            escapeEnemiesParent = enemiesParent.Find("EscapeEnemies");
            mainEnemiesParent = enemiesParent.Find("MainEnemies");
        };
   

        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnEscapeSequence(int time)
    {
        foreach(Transform thing in onEscapeParent)
        {
            thing.gameObject.SetActive(true);
        }
    }

    public virtual void TriggerRoom()
    {
        if (roomTriggered || roomComplete) return;

        foreach (GameObject door in doors)
        {
            door.GetComponent<DoorHandler>().CloseDoor();
        }

        roomTriggered = true;
    }

    public void WipeRoom()
    {
        triggerReward = false;
        foreach(Transform child in mainEnemiesParent)
        {
            Destroy(child.gameObject);
        }
        TriggerRoom();
    }

    public void SpawnEnemies()
    {
        if(enemysSpawned) return;

        enemysSpawned = true;

        EnableEnemies(mainEnemiesParent);

        foreach (GameObject door in doors)
        {
            door.GetComponent<DoorHandler>().OpenDoor();
        }
    }

    public void EnableEnemies(Transform parent)
    {
        if(parent == null) return;
        foreach (Transform enemy in parent)
        {
            enemy.gameObject.SetActive(true);
        }
    }

    public virtual void FinishRoom()
    {
        if (roomComplete) return;
        roomComplete = true;

        foreach (GameObject door in doors)
        {
            door.GetComponent<DoorHandler>().OpenDoor();
        }

        foreach (Transform go in onRoomCompleteParent)
        {
            go.gameObject.SetActive(true);
        }

        if(triggerReward)
        {
            Events.UpgradeEvents.TriggerUpgrade?.Invoke(upgradeType);
            Events.GameEvents.AddVolume?.Invoke(visualEffect, visualEffectPriority);
        }

        if (finalRoom)
        {
            safe.GetComponent<EndSafe>().canTrigger = true;
        }
    }




    private void Update()
    {
        if(!roomTriggered) return;

        if (mainEnemiesParent.childCount > 0) return;

        FinishRoom();
    }
}
