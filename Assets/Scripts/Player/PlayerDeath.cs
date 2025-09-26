using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] HealthComponent healthComponent;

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
        print("Ded");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
