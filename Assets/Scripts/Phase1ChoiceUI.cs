using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows and hides the Phase 1 choice prompt, the decision progress, and the
/// "choice recorded" feedback.
/// </summary>
public class Phase1ChoiceUI : MonoBehaviour
{
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private Text leftText;
    [SerializeField] private Text rightText;
    [SerializeField] private Text promptText;
    [SerializeField] private Text progressText;
    [SerializeField] private Text completeText;
    [SerializeField] private Text recordedText;

    private void Awake()
    {
        Transform prompt = transform.Find("PromptRoot");
        if (prompt != null)
        {
            promptRoot = prompt.gameObject;
            leftText = FindText(prompt, "LeftText");
            rightText = FindText(prompt, "RightText");
            promptText = FindText(prompt, "PromptText");
            progressText = FindText(prompt, "ProgressText");
        }

        Transform complete = transform.Find("CompleteText");
        if (complete != null)
        {
            completeText = complete.GetComponent<Text>();
        }

        Transform recorded = transform.Find("RecordedText");
        if (recorded != null)
        {
            recordedText = recorded.GetComponent<Text>();
        }

        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
        }
        if (recordedText != null)
        {
            recordedText.gameObject.SetActive(false);
        }
    }

    private Text FindText(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        return child != null ? child.GetComponent<Text>() : null;
    }

    public void ShowOptions(int gateIndex, string leftChoice, string rightChoice)
    {
        if (leftText != null)
        {
            leftText.text = leftChoice;
        }
        if (rightText != null)
        {
            rightText.text = rightChoice;
        }
        if (promptText != null)
        {
            promptText.text = "选择你的行动";
        }
        if (progressText != null)
        {
            progressText.text = "DECISION " + gateIndex.ToString("00") + " / 05";
        }
        if (promptRoot != null)
        {
            promptRoot.SetActive(true);
        }
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
        }
        if (recordedText != null)
        {
            recordedText.gameObject.SetActive(false);
        }
    }

    public void HideOptions()
    {
        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
    }

    public void ShowRecorded()
    {
        if (recordedText != null)
        {
            recordedText.text = "CHOICE RECORDED";
            recordedText.gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(HideRecordedAfterDelay());
        }
    }

    private IEnumerator HideRecordedAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);
        if (recordedText != null)
        {
            recordedText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Hides all Phase 1 choice UI and clears the progress text for a new round.
    /// </summary>
    public void ResetForRestart()
    {
        StopAllCoroutines();

        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
        }
        if (recordedText != null)
        {
            recordedText.gameObject.SetActive(false);
        }
        if (progressText != null)
        {
            progressText.text = string.Empty;
        }
    }

    public void ShowComplete()
    {
        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
        if (recordedText != null)
        {
            recordedText.gameObject.SetActive(false);
        }
        if (completeText != null)
        {
            completeText.gameObject.SetActive(true);
            completeText.text = "Phase 1 完成";
        }
    }
}
