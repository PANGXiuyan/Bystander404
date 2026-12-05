using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows and hides the on-screen choice prompt (left/right options and a
/// completion message) during Phase 1.
/// </summary>
public class Phase1ChoiceUI : MonoBehaviour
{
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private Text leftText;
    [SerializeField] private Text rightText;
    [SerializeField] private Text promptText;
    [SerializeField] private Text completeText;

    private void Awake()
    {
        Transform prompt = transform.Find("PromptRoot");
        if (prompt != null)
        {
            promptRoot = prompt.gameObject;
            leftText = FindText(prompt, "LeftText");
            rightText = FindText(prompt, "RightText");
            promptText = FindText(prompt, "PromptText");
        }

        Transform complete = transform.Find("CompleteText");
        if (complete != null)
        {
            completeText = complete.GetComponent<Text>();
        }

        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
        }
    }

    private Text FindText(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        return child != null ? child.GetComponent<Text>() : null;
    }

    public void ShowOptions(string leftChoice, string rightChoice)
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
            promptText.text = "按 A 选择左门    按 D 选择右门";
        }
        if (promptRoot != null)
        {
            promptRoot.SetActive(true);
        }
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
        }
    }

    public void HideOptions()
    {
        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
    }

    public void ShowComplete()
    {
        if (promptRoot != null)
        {
            promptRoot.SetActive(false);
        }
        if (completeText != null)
        {
            completeText.gameObject.SetActive(true);
            completeText.text = "Phase 1 完成";
        }
    }
}
