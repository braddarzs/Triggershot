using System.Collections;
using UnityEngine;

public class EnemyInitialize : MonoBehaviour
{
    [SerializeField] int difficultyToSpawn;
    private IEnumerator Start()
    {
        while (GameManager.Instance == null)
            yield return null;

        RegisterEnemy();
        gameObject.SetActive(false);
    }

    private void RegisterEnemy()
    {
        GameManager.Instance.enemies.Add(gameObject);

        switch (difficultyToSpawn)
        {
            case 1:
                GameManager.Instance.difficulty1Enemies.Add(gameObject);
                break;
            case 2:
                GameManager.Instance.difficulty2Enemies.Add(gameObject);
                break;
            case 3:
                GameManager.Instance.difficulty3Enemies.Add(gameObject);
                break;
            default:
                GameManager.Instance.difficulty1Enemies.Add(gameObject);
                break;
        }
    }
}
