using System;
using System.Collections;
using UnityEngine;

public class InititizeSceneEndless : MonoBehaviour
{
    [SerializeField] bool unfreezeGame;

    [SerializeField] bool unlockCursor;

    [SerializeField] WaveSystem waveSystem;

    private void Awake()
    {
        if(unfreezeGame)
        {
            Time.timeScale = 1.0f;
        }

        if(unlockCursor)
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        int difficulty = ES3.Load<int>("Difficulty",2);

        HealthComponent playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<HealthComponent>();

        switch(difficulty)
        {
            case 1:
                waveSystem.difficultyHealthScaling = 0.5f;
                playerHealth.ChangeMaxHealth(50);
                playerHealth.ChangeHealth(50);
                break;

            case 2:
                break;

            case 3:
                waveSystem.difficultyHealthScaling = 1.5f;
                playerHealth.ChangeMaxHealth(-75);
                playerHealth.ChangeHealth(-75);
                break;
        }
    }
}
