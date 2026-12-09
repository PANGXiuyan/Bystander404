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

    internal int VisibleGate { get; private set; }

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
        VisibleGate = gateIndex;
        if (leftText != null)
        {
            leftText.text = ChoiceCaption(leftChoice);
        }
        if (rightText != null)
        {
            rightText.text = ChoiceCaption(rightChoice);
        }
        if (promptText != null)
        {
            promptText.text = "请选择你的回应 · Choose your action";
        }
        if (progressText != null)
        {
            progressText.text = "选择 · DECISION " + gateIndex.ToString("00") + " / 05";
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

    private static string ChoiceCaption(string choice)
    {
        switch (choice)
        {
            case "Stay Silent": return "保持沉默 · Stay Silent";
            case "Join the Mockery": return "加入嘲讽 · Join the Mockery";
            case "Speak Up": return "发声 · Speak Up";
            case "Repost": return "转发 · Repost";
            case "Report": return "举报 · Report";
            default: return choice;
        }
    }

    public void HideOptions()
    {
        VisibleGate = 0;
        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
    }

    public void ShowRecorded()
    {
        if (recordedText != null)
        {
            recordedText.text = "已记录选择 · Choice recorded";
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
        VisibleGate = 0;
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
        VisibleGate = 0;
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
            completeText.text = "第一关完成 · Stage 1 complete";
        }
    }
}
