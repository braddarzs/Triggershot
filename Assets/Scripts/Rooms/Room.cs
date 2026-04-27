using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    [SerializeField] SO_BrainDialogue finalRoomDialogue;
    [SerializeField] GameObject gameOverPrefab;
    [SerializeField] MMF_Player countdownFeedback;
    [SerializeField] MMF_Player finalCountdownFeedback;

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

        if (finalRoom)
        {
            StartCoroutine(FinalRoomSequence());
            return;
        }

        if (triggerReward)
        {
            Events.UpgradeEvents.TriggerUpgrade?.Invoke(upgradeType);
            Events.GameEvents.AddVolume?.Invoke(visualEffect, visualEffectPriority);
        }
        
    }

    private IEnumerator FinalRoomSequence()
    {
        MMSoundManager.Instance.MuteMusic();
        foreach (GameObject door in doors)
        {
            door.GetComponent<DoorHandler>().CloseDoor();
        }

        Events.UIEvents.StartDialogue?.Invoke(finalRoomDialogue);

        yield return new WaitForSeconds(11f);

        Events.GameEvents.AddVolume?.Invoke(visualEffect, visualEffectPriority);

        safe.GetComponent<EndSafe>().canTrigger = true;

        yield return new WaitForSeconds(3f);

        StartEscape();

        GameObject.FindGameObjectWithTag("MusicManager").GetComponent<AudioSource>().pitch = 1.1f;
        MMSoundManager.Instance.UnmuteMusic();
    }

    public void OpenDoors()
    {
        foreach (GameObject door in doors)
        {
            door.GetComponent<DoorHandler>().OpenDoor();
        }
    }

    private void StartEscape()
    {
        Events.GameEvents.ExitEnabled?.Invoke(60);
        StartCoroutine(EscapeCountdown(60));
    }

    private IEnumerator EscapeCountdown(int time)
    {
        for (int i = 0; i < 59; i++)
        {
            yield return new WaitForSeconds(1);
            countdownFeedback.PlayFeedbacks();
        }
        yield return new WaitForSeconds(1);
        finalCountdownFeedback.PlayFeedbacks();

        Instantiate(gameOverPrefab, GameObject.FindGameObjectWithTag("UI").transform);
    }

    private void Update()
    {
        if(!roomTriggered) return;

        if (mainEnemiesParent.childCount > 0) return;

        FinishRoom();
    }
}
