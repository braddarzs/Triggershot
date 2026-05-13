using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class DifficultySelect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject fadeImageObject;


    [Header("To Initialize")]
    [SerializeField] MenuTitle menuTitle;
    [SerializeField] GameObject main;
    [SerializeField] WeaponSelect weaponSelect;


    [Header("Feedbacks")]
    [SerializeField] MMF_Player fadeInFeedback;
    [SerializeField] MMF_Player fadeOutFeedback;

    private string levelToLoad;
    public InputActionReference EscapeAction;

    public SelectScreenSO selectScreenData;
    private bool canEscape = false;

    private void OnEnable()
    {
        EscapeAction.action.performed += CloseDifficultySelect;
    }
    private void OnDisable()
    {
        EscapeAction.action.performed -= CloseDifficultySelect;
    }

    public void CloseDifficultySelect(InputAction.CallbackContext ctx)
    {
        if (!main.activeSelf || !canEscape) return;
        main.SetActive(false);
        canEscape = false;
        weaponSelect.Init(levelToLoad, selectScreenData);
        
    }
    private IEnumerator EscapeTimer()
    {
        yield return new WaitForSeconds(2f);
        canEscape = true;
    }

    public void Init(string level,SelectScreenSO selectScreenSO)
    {
        StartCoroutine(EscapeTimer());
        levelToLoad = level;
        selectScreenData = selectScreenSO;
        main.SetActive(true);
        menuTitle.Init();
    }

    public void LevelSelected(string level)
    {
        StartCoroutine(StartGameRoutine(level));    
    }

    private IEnumerator StartGameRoutine(string level)
    {
        fadeImageObject.SetActive(true);
        fadeInFeedback.PlayFeedbacks();
        yield return StartCoroutine(fadeInFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));
        SceneManager.LoadScene(level);
    }

    public void OnDifficultySelected(int difficulty)
    {
        print("here");
        ES3.Save("Difficulty", difficulty);
        LevelSelected(levelToLoad);
    }
}
