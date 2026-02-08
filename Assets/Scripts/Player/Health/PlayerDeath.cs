using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] GameObject gameOverScreenPrefab;
    [SerializeField] MMF_Player deathFeedback;


    public void HandleDeath()
    {
         StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        transform.GetComponent<Look>().enabled = false;
        transform.GetComponent<Move>().enabled = false;
        transform.GetComponent<Slide>().enabled = false;
        transform.GetComponent<Dash>().enabled = false;
        transform.GetComponent<Jump>().enabled = false;
        transform.GetComponent<EquipmentHandler>().currentGun.gameObject.SetActive(false);
        transform.GetComponent<EquipmentHandler>().currentGadget.gameObject.SetActive(false);

        yield return StartCoroutine(deathFeedback.PlayFeedbacksCoroutine(transform.position));

        GameObject upgradesPanel = Instantiate(gameOverScreenPrefab, GameObject.FindGameObjectWithTag("UI").transform);
    }
}
