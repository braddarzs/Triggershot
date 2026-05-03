using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    Coroutine currentDialogue;
    bool canBeInterrupted;
    private AudioSource audioSource;

    [SerializeField] TMP_Text dialogueText;
    [SerializeField] GameObject visual;

    private static readonly Regex CustomTagRegex =
        new Regex(@"<\s*(wait|speed|pitch|displace|clear)\s*(?:=\s*([^>]*?)\s*)?>",
                  RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        Events.UIEvents.StartDialogue += LoadDialogueFile;
        Events.GameEvents.GamePaused += PauseAudio;
        Events.GameEvents.GameResumed += ResumeAudio;
    }

    private void OnDisable()
    {
        Events.UIEvents.StartDialogue -= LoadDialogueFile;
        Events.GameEvents.GamePaused -= PauseAudio;
        Events.GameEvents.GameResumed -= ResumeAudio;
    }

    private void PauseAudio()
    {
        audioSource.Pause();
    }

    private void ResumeAudio()
    {
        audioSource.UnPause();
    }

    private void LoadDialogueFile(SO_BrainDialogue brainDialogue)
    {
        dialogueText.text = "";
        StopAllCoroutines();
        string path = Path.Combine(Application.streamingAssetsPath, brainDialogue.dialogueFile);
        if (!File.Exists(path))
        {
            Debug.LogError($"Dialogue file not found at path: {path}");
            return;
        }

        string[] allLines = File.ReadAllLines(path);
        Dictionary<string, List<string>> dialogues = ParseDialogueSections(allLines);

        if (dialogues.TryGetValue(brainDialogue.dialogueID, out List<string> lines))
            canBeInterrupted = brainDialogue.interruptable;
            currentDialogue = StartCoroutine(StartDialogue(lines));

    }

    private IEnumerator StartDialogue(List<string> lines)
    {
        visual.SetActive(true);
        foreach (string originalLine in lines)
        {
            string line = originalLine;
            Dictionary<string, string> tags = ExtractTags(ref line);

            float waitTime = 0f;
            if (tags.TryGetValue("wait", out string waitValue))
                float.TryParse(waitValue.Replace("f", ""), out waitTime);

            float letterSpeed = 0.01f;
            if (tags.TryGetValue("speed", out string speedValue))
                float.TryParse(speedValue.Replace("f", ""), out letterSpeed);

            float brainSoundPitch = 1f;
            if (tags.TryGetValue("pitch", out string pitchValue))
                float.TryParse(pitchValue.Replace("f", ""), out brainSoundPitch);
            audioSource.pitch = brainSoundPitch;

            if (tags.ContainsKey("clear"))
                dialogueText.text = "";

            yield return StartCoroutine(TypeLine(line, letterSpeed));

            yield return new WaitForSeconds(waitTime);
        }

        currentDialogue = null;
        visual.SetActive(false);
        dialogueText.text = "";
    }

    private IEnumerator TypeLine(string line, float letterSpeed)
    {
        audioSource.Play();

        int i = 0;

        while (i < line.Length)
        {

            if (line[i] == '<')
            {
                int closingIndex = line.IndexOf('>', i);
                if (closingIndex != -1)
                {
                    dialogueText.text += line.Substring(i, closingIndex - i + 1);
                    i = closingIndex + 1;
                    continue;
                }
            }

            dialogueText.text += line[i];
            i++;

            yield return new WaitForSeconds(letterSpeed);
        }

        audioSource.Stop();
    }

    private Dictionary<string, string> ExtractTags(ref string line)
    {
        var tags = new Dictionary<string, string>();

        foreach (Match m in CustomTagRegex.Matches(line))
        {
            string key = m.Groups[1].Value.ToLowerInvariant().Trim();
            string val = m.Groups[2].Success ? m.Groups[2].Value.Trim() : "true";
            tags[key] = val;
        }

        line = CustomTagRegex.Replace(line, "");

        return tags;
    }

    private Dictionary<string, List<string>> ParseDialogueSections(string[] lines)
    {
        Dictionary<string, List<string>> result = new Dictionary<string, List<string>>();
        string currentSection = null;

        foreach (string rawLine in lines)
        {

            string line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.StartsWith("#"))
            {
                currentSection = line.Substring(1).Trim();
                if (!result.ContainsKey(currentSection))
                    result[currentSection] = new List<string>();
            }
            else if (currentSection != null)
            {
                result[currentSection].Add(line);
            }
        }

        return result;
    }

}
