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
    [SerializeField] string upgradeType;
    [SerializeField] VolumeProfile visualEffect;
    [SerializeField] int visualEffectPriority;

    private Transform enemiesParent;
    private Transform mainEnemiesParent;
    [HideInInspector]
    public Transform escapeEnemiesParent;

    //TEMP
    [SerializeField] bool finalRoom = false;
    [SerializeField] int timeToEscape;
    [SerializeField] GameObject gameOverPrefab;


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
        
        if(enemiesParent != null ) {
            escapeEnemiesParent = enemiesParent.Find("EscapeEnemies");
            mainEnemiesParent = enemiesParent.Find("MainEnemies");
        };
   

        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnEscapeSequence(int time)
    {
        EnableEnemies(escapeEnemiesParent);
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

        Events.UpgradeEvents.TriggerUpgrade?.Invoke(upgradeType);
        Events.GameEvents.AddVolume?.Invoke(visualEffect, visualEffectPriority);
        if (finalRoom)
        {
            Events.GameEvents.ExitEnabled?.Invoke(timeToEscape);
            StartCoroutine(EscapeCountdown(timeToEscape));
        }
    }

    private IEnumerator EscapeCountdown(int time)
    {
        print("waiting" + time.ToString());
        yield return new WaitForSeconds(time);

        GameObject upgradesPanel = Instantiate(gameOverPrefab, GameObject.FindGameObjectWithTag("UI").transform);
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

        if (mainEnemiesParent.childCount > 0) return;

        FinishRoom();
    }
}
