#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

internal static class Phase2LanternCheck
{
    private const string Running = "Bystander404.CheckPhase2Lanterns";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static IEnumerator<int> checks;
    private static float previousListenerVolume;

    [MenuItem("Tools/Bystander 404/Verify Stage 2 Lanterns")]
    private static void Launch()
    {
        if (EditorApplication.isPlaying || EditorSceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Stop Play Mode and save the active scene first.");
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        SessionState.SetBool(Running, true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Register()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Running, false))
            {
                SessionState.EraseBool(Running);
                previousListenerVolume = AudioListener.volume;
                checks = Check();
                EditorApplication.update += Tick;
            }
            if (state == PlayModeStateChange.ExitingPlayMode && checks != null)
                Stop();
        };
    }

    private static void Tick()
    {
        try
        {
            if (checks.MoveNext()) return;
            Debug.Log("[Stage 2 Lanterns] PASS");
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
        Stop();
        EditorApplication.ExitPlaymode();
    }

    private static void Stop()
    {
        EditorApplication.update -= Tick;
        checks.Dispose();
        checks = null;
        AudioListener.volume = previousListenerVolume;
    }

    private static IEnumerator<int> Check()
    {
        for (int end = Time.frameCount + 6; Time.frameCount < end;) yield return 0;
        Require(GameObject.Find("Paper Lantern - Platform_Start") == null, "No sensors or audio in Stage 1");
        CompleteChoices();
        for (int end = Time.frameCount + 12;
            Time.frameCount < end && GameObject.Find("Paper Lantern - Platform_Start") == null;) yield return 0;
        GameObject lamp = GameObject.Find("Paper Lantern - Platform_Start");
        Require(lamp != null, "Stage 2 spawned its lanterns");
        var light = lamp.GetComponent<Light>();
        var audio = lamp.GetComponent<AudioSource>();
        var player = GameObject.Find("Player");
        Vector3 spawn = GameObject.Find("Phase2Start").transform.position;
        Require(!light.enabled && !audio.isPlaying, "An untouched lamp starts dark and silent");

        MovePlayer(player, spawn + Vector3.forward * 1.2f);
        for (int end = Time.frameCount + 1; Time.frameCount < end;) yield return 0;
        Require(light.enabled && light.intensity > 0 && audio.isPlaying, "Warm light and positional one-shot start together");
        Require(audio.spatialBlend == 1f && audio.transform.position == light.transform.position, "Sound originates at the lamp");
        var shade = GameObject.Find("Paper Lantern Shade - Platform_Start").GetComponent<SpriteRenderer>();
        var glow = new MaterialPropertyBlock();
        shade.GetPropertyBlock(glow);
        Require(shade.sharedMaterial.shader.isSupported && glow.GetFloat("_Glow") > 0f,
            "Shade emission starts in the same frame");
        Debug.Log("[Stage 2 Lanterns] First entry: lit and emitted positional audio");

        for (float end = Time.realtimeSinceStartup + 0.42f; Time.realtimeSinceStartup < end;) yield return 0;
        Require(!audio.isPlaying && light.enabled, "Lamp remains on after the click");
        MovePlayer(player, spawn + Vector3.down * 10f);
        for (int end = Time.frameCount + 3; Time.frameCount < end;) yield return 0;
        Require(RoundManager.Instance.FallsThisRound == 1, "Real fall respawn stayed in round one");
        MovePlayer(player, spawn + Vector3.forward * 1.2f);
        for (int end = Time.frameCount + 2; Time.frameCount < end;) yield return 0;
        Require(light.enabled && !audio.isPlaying, "Reapproach after respawn is silent");
        Debug.Log("[Stage 2 Lanterns] Same-round fall and re-entry: remained lit and silent");

        for (int i = 0; i < 2; i++)
        {
            MovePlayer(player, spawn + Vector3.down * 10f);
            for (int end = Time.frameCount + 3; Time.frameCount < end;) yield return 0;
        }
        Require(RoundManager.Instance.CurrentRound == 2 && !lamp.activeInHierarchy, "Three real falls returned to Stage 1 and reset the round");
        CompleteChoices();
        for (int end = Time.frameCount + 5; Time.frameCount < end;) yield return 0;
        Require(lamp.activeInHierarchy && !light.enabled, "Second round starts dark");
        MovePlayer(player, spawn + Vector3.forward * 1.2f);
        for (int end = Time.frameCount + 1; Time.frameCount < end;) yield return 0;
        Require(light.enabled && audio.isPlaying, "Second round can light and click again");
        Debug.Log("[Stage 2 Lanterns] Real round reset and re-entry: lamp lights and clicks again");

        var controller = UnityEngine.Object.FindAnyObjectByType<Phase2Controller>();
        typeof(Phase2Controller).GetField("lanternSfxMuted", Private).SetValue(controller, true);
        var nextLamp = GameObject.Find("Paper Lantern - Platform_2");
        Bounds next = GameObject.Find("Platform_2").GetComponent<MeshRenderer>().bounds;
        MovePlayer(player, new Vector3(next.center.x, next.max.y + 0.5f, next.min.z + 0.5f));
        for (int end = Time.frameCount + 2; Time.frameCount < end;) yield return 0;
        Require(nextLamp.GetComponent<Light>().enabled && !nextLamp.GetComponent<AudioSource>().isPlaying,
            "Muted SFX still permits the lamp to light");
        Debug.Log("[Stage 2 Lanterns] SFX mute: next lamp lights with no click");
    }

    private static void MovePlayer(GameObject player, Vector3 position)
    {
        var movement = player.GetComponent<PlayerController>();
        if (movement != null) movement.ResetVerticalVelocity();
        player.transform.position = position;
        Physics.SyncTransforms();
    }

    private static void CompleteChoices()
    {
        var runner = UnityEngine.Object.FindAnyObjectByType<Phase1AutoRunner>();
        FieldInfo state = typeof(Phase1AutoRunner).GetField("state", Private);
        state.SetValue(runner, Enum.Parse(state.FieldType, "Complete"));
    }

    private static void Require(bool success, string description)
    {
        if (!success) throw new InvalidOperationException("[Stage 2 Lanterns] FAIL: " + description);
    }
}
#endif
