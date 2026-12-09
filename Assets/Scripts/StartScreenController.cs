using UnityEngine;

/// <summary>
/// Shows the Phase 1 start screen, then the opening letter and optional briefing.
/// The existing Start binding is retained; the runner starts after both are read.
/// </summary>
public class StartScreenController : MonoBehaviour
{
    [SerializeField] private Phase1AutoRunner phase1AutoRunner;
    [SerializeField] private GameObject startScreenRoot;
    [SerializeField] private LetterIntroController letterIntro;

    private RectTransform preSurvey;

    private void Awake()
    {
        if (startScreenRoot != null)
        {
            preSurvey = SurveyPaperCard.Create(startScreenRoot.transform, true);
            if (preSurvey != null)
            {
                preSurvey.anchorMin = preSurvey.anchorMax = new Vector2(0.74f, 0.46f);
                preSurvey.anchoredPosition = Vector2.zero;
            }
        }

        if (letterIntro != null) return;
        Canvas canvas = startScreenRoot != null ? startScreenRoot.GetComponentInParent<Canvas>(true) : null;
        if (canvas == null) return;
        var prefab = Resources.Load<GameObject>("FlowUI/LetterIntro");
        if (prefab == null || !prefab.activeSelf) return;
        var root = Instantiate(prefab, canvas.transform, false);
        root.name = "LetterIntroRoot";
        letterIntro = root.GetComponent<LetterIntroController>();
    }

    private bool started = false;

    /// <summary>
    /// Called by the existing Start button. Begins the opening sequence exactly once.
    /// </summary>
    public void OnStartClicked()
    {
        if (started)
        {
            return;
        }
        started = true;
        if (preSurvey != null) preSurvey.gameObject.SetActive(false);
        StageMusicPlayer.StartParkourMusic();

        if (startScreenRoot != null)
        {
            startScreenRoot.SetActive(false);
        }
        if (letterIntro != null) letterIntro.Play(ShowPhase1Briefing);
        else ShowPhase1Briefing();
    }

    private void ShowPhase1Briefing()
    {
        StageBriefing.Show(1, () => {
            if (this != null && phase1AutoRunner != null) phase1AutoRunner.StartRunning();
        });
    }

    /// <summary>
    /// Shows the start screen again and allows Phase 1 to be restarted.
    /// </summary>
    public void ResetForRestart()
    {
        started = false;
        if (letterIntro != null) letterIntro.ResetForRestart();

        if (startScreenRoot != null)
        {
            startScreenRoot.SetActive(true);
        }
    }
}
