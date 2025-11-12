using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] HealthComponent healthComponent;
    [SerializeField] GameObject gameOverScreenPrefab;

    private void OnEnable()
    {
        if (!healthComponent) return;
        healthComponent.OnDeath += ResetScene;
    }

    private void OnDisable()
    {
        if (!healthComponent) return;
        healthComponent.OnDeath -= ResetScene;
    }


    private void ResetScene()
    {
        GameObject upgradesPanel = Instantiate(gameOverScreenPrefab, GameObject.FindGameObjectWithTag("UI").transform);
    }
}
