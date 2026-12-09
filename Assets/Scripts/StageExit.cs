using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Single entry point for leaving Stage 2 and entering the sandbox scene.</summary>
public static class StageExit
{
    public const string SandboxSceneName = "Phase3Sandbox";

    public static void GoToSandbox()
    {
        if (!Application.CanStreamedLevelBeLoaded(SandboxSceneName))
        {
            Debug.LogError("[StageExit] Scene is not in Build Settings: " + SandboxSceneName);
            return;
        }
        SceneManager.LoadScene(SandboxSceneName);
    }
}
