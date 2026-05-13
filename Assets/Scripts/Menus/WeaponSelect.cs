using MoreMountains.Feedbacks;
using Newtonsoft.Json.Bson;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WeaponSelect : MonoBehaviour
{
    private string levelToLoad = string.Empty;
    private SelectScreenSO selectScreenData;
    [Header("References")]

    [SerializeField] GameObject bg;
    [SerializeField] GameObject main;
    [SerializeField] GameObject levelSelectMain;
    [SerializeField] TMP_Text bestTimeCount;
    [SerializeField] TMP_Text bestTimeTitle;
    [SerializeField] TMP_Text bestWaveCount;
    [SerializeField] TMP_Text bestWaveTitle;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] GameObject startButton;
    [SerializeField] CollectablesHandler collectablesHandler;
    [SerializeField] GameObject fadeImageObject;
    [SerializeField] DifficultySelect difficultySelect;

    [Header("Feedbacks")]
    [SerializeField] MMF_Player[] onStartFeedback;
    [SerializeField] MMF_Player fadeInFeedback;
    [SerializeField] MMF_Player fadeOutFeedback;

    private bool weaponSelected = false;
    private bool gadgetSelected = false;

    public InputActionReference EscapeAction;

    private bool canEscape = false;

    private void OnEnable()
    {
        EscapeAction.action.performed += CloseWeaponSelectCtx;
    }
    private void OnDisable()
    {
        EscapeAction.action.performed -= CloseWeaponSelectCtx;
    }

    private void CloseWeaponSelectCtx(InputAction.CallbackContext ctx)
    {
        if (!main.activeSelf || !canEscape) return;
        CloseWeaponSelect();
    }

    public void CloseWeaponSelect()
    {
        canEscape = false;
        StopAllCoroutines();
        main.SetActive(false);
        bg.SetActive(false);

        levelSelectMain.SetActive(true);

        bestTimeCount.gameObject.SetActive(true);
        bestTimeTitle.gameObject.SetActive(true);
        bestWaveCount.gameObject.SetActive(true);
        bestWaveTitle.gameObject.SetActive(true);


    }

    private IEnumerator EscapeTimer()
    {
        yield return new WaitForSeconds(2f);
        canEscape = true;
    }

    public void Init(string level,SelectScreenSO selectScreenSO)
    {
        bg.SetActive(true);
        main.SetActive(true);
        StartCoroutine(EscapeTimer());
        print(selectScreenSO);
        if (!string.IsNullOrEmpty(selectScreenSO.bestWaveId))
        {
            print("here");
            bestTimeCount.gameObject.SetActive(false);
            bestTimeTitle.gameObject.SetActive(false);
            bestWaveCount.text = ES3.Load(selectScreenSO.bestWaveId, 0).ToString();
        }
        else if (!string.IsNullOrEmpty(selectScreenSO.bestTimeId))
        {
            print("here2");
            bestWaveCount.gameObject.SetActive(false);
            bestWaveTitle.gameObject.SetActive(false);
            bestTimeCount.text = CalculateTime(ES3.Load(selectScreenSO.bestTimeId, 0f));
        }
        titleText.text = selectScreenSO.stageName;
        descriptionText.text = selectScreenSO.stageDescription;

        levelToLoad = level;
        selectScreenData = selectScreenSO;

        collectablesHandler.Init(selectScreenSO);
        foreach (MMF_Player feedbacks in onStartFeedback)
        {
            feedbacks.PlayFeedbacks();
        }
    }

    private string CalculateTime(float time)
    {
        if (time <= 0f) return "N/A";

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        //int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        return $"{minutes:00}M{seconds:00}S";
    }

    public void OnWeaponSelect(int weaponID)
    {
        weaponSelected = true;
        ES3.Save("WeaponID",weaponID);
        CheckIfCanStart();
    }
    public void OnGadgetSelect(int gadgetID)
    {
        gadgetSelected = true;
        ES3.Save("GadgetID", gadgetID);
        CheckIfCanStart();
    }

    private void CheckIfCanStart()
    {
        if(gadgetSelected && weaponSelected && !startButton.activeSelf)
        {
            startButton.SetActive(true);
        }
    }

    public void OpenDifficultySelect() => StartCoroutine(DifficultySelectAnimation(levelToLoad));

    private IEnumerator DifficultySelectAnimation(string level)
    {

        fadeImageObject.SetActive(true);
        yield return StartCoroutine(fadeInFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));

        //weaponSelectFeedback.PlayFeedbacks();
        //yield return StartCoroutine(fadeOutFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));
        difficultySelect.Init(level,selectScreenData);
        fadeImageObject.SetActive(false);

        CloseWeaponSelect();
        main.SetActive(false);
    }

}
