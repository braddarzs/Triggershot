using System;
using System.Collections;
using UnityEngine;

public class InititizeScene : MonoBehaviour
{
    [SerializeField] bool unfreezeGame;

    [SerializeField] bool unlockCursor;

    [SerializeField] bool setupDifficulty = true;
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
        if (!setupDifficulty) yield break;
        yield return new WaitForSeconds(2f);
        int difficulty = ES3.Load<int>("Difficulty",2);

        while (GameObject.FindGameObjectWithTag("Player") == null)
        {
            yield return null;
        }
        HealthComponent playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<HealthComponent>();

        switch(difficulty)
        {
            case 1:
                foreach (GameObject enemy in GameManager.Instance.enemies)
                {
                    HealthComponent enemyHealth = enemy.GetComponent<HealthComponent>();
                    enemyHealth.ChangeMaxHealth(Mathf.RoundToInt(-enemyHealth.Health * 0.25f));
                    enemyHealth.ChangeHealth(Mathf.RoundToInt(-enemyHealth.Health * 0.25f));
                }
                playerHealth.ChangeMaxHealth(50);
                playerHealth.ChangeHealth(50);
                foreach(GameObject enemy in GameManager.Instance.difficulty2Enemies)
                {
                    Destroy(enemy);
                }
                foreach (GameObject enemy in GameManager.Instance.difficulty3Enemies)
                {
                    Destroy(enemy);
                }
                break;

            case 2:
                foreach (GameObject enemy in GameManager.Instance.difficulty3Enemies)
                {
                    Destroy(enemy);
                }
                break;

            case 3:
                foreach (GameObject enemy in GameManager.Instance.enemies)
                {
                    HealthComponent enemyHealth = enemy.GetComponent<HealthComponent>();
                    enemyHealth.ChangeMaxHealth(Mathf.RoundToInt(enemyHealth.Health * 0.5f));
                    enemyHealth.ChangeHealth(Mathf.RoundToInt(enemyHealth.Health * 0.5f));
                }
                playerHealth.ChangeMaxHealth(-75);
                playerHealth.ChangeHealth(-75);
                break;
        }
    }
}
