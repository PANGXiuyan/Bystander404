using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the Phase 2 intro (VICTIM PERSPECTIVE + controls hint) when the
/// Phase 2 HUD is enabled, then hides each element after its own delay.
/// </summary>
public class Phase2HUDController : MonoBehaviour
{
    [SerializeField] private Text introText;
    [SerializeField] private Text controlsHint;

    private const float IntroDuration = 4f;
    private const float ControlsDuration = 8f;

    private void Awake()
    {
        if (introText == null)
        {
            Transform intro = transform.Find("IntroText");
            if (intro != null)
            {
                introText = intro.GetComponent<Text>();
            }
        }
        if (controlsHint == null)
        {
            Transform controls = transform.Find("ControlsHint");
            if (controls != null)
            {
                controlsHint = controls.GetComponent<Text>();
            }
        }

        if (introText != null)
        {
            introText.gameObject.SetActive(false);
        }
        if (controlsHint != null)
        {
            controlsHint.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        ShowIntro();
    }

    private void ShowIntro()
    {
        StopAllCoroutines();

        if (introText != null)
        {
            introText.text = "受害者视角 · Victim perspective";
            introText.gameObject.SetActive(true);
            StartCoroutine(HideAfter(introText, IntroDuration));
        }
        if (controlsHint != null)
        {
            controlsHint.text = "WASD 移动 / Move     空格跳跃 / Space to jump";
            controlsHint.gameObject.SetActive(true);
            StartCoroutine(HideAfter(controlsHint, ControlsDuration));
        }
    }

    private IEnumerator HideAfter(Text text, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (text != null)
        {
            text.gameObject.SetActive(false);
        }
    }
}
