using MoreMountains.Feedbacks;
using Newtonsoft.Json.Bson;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class WeaponSelect : MonoBehaviour
{
    private string levelToLoad = string.Empty;

    [Header("References")]

    [SerializeField] GameObject bg;
    [SerializeField] GameObject main;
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

    public void Init(string level,SelectScreenSO selectScreenSO)
    {
        bg.SetActive(true);
        main.SetActive(true);
        print(selectScreenSO);
        if(selectScreenSO.bestWaveId != "")
        {
            print("here");
            bestTimeCount.gameObject.SetActive(false);
            bestTimeTitle.gameObject.SetActive(false);
            bestWaveCount.text = ES3.Load(selectScreenSO.bestWaveId, 0).ToString();
        }
        else
        {
            print("here2");
            bestWaveCount.gameObject.SetActive(false);
            bestWaveTitle.gameObject.SetActive(false);
            bestTimeCount.text = CalculateTime(ES3.Load(selectScreenSO.bestTimeId, 0f));
        }
        titleText.text = selectScreenSO.stageName;
        descriptionText.text = selectScreenSO.stageDescription;

        levelToLoad = level;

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
        difficultySelect.Init(level);
        fadeImageObject.SetActive(false);

        main.SetActive(false);
    }

}
