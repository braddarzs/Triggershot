using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] GameObject gameOverScreenPrefab;



    public void HandleDeath()
    {
        GameObject upgradesPanel = Instantiate(gameOverScreenPrefab, GameObject.FindGameObjectWithTag("UI").transform);
    }
}
