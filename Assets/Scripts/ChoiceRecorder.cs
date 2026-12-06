using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores the player's gate choices and accumulates HarassmentPressure.
/// The pressure value is kept in the background and is never shown to the player.
/// </summary>
public class ChoiceRecorder : MonoBehaviour
{
    /// <summary>
    /// The single ChoiceRecorder in the scene, found by other scripts.
    /// </summary>
    public static ChoiceRecorder Instance { get; private set; }

    [Tooltip("Accumulated harassment pressure. Never displayed to the player.")]
    [SerializeField] private float harassmentPressure = 0f;

    private readonly List<string> recordedChoices = new List<string>();

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// Records one gate choice and updates HarassmentPressure.
    /// Pressure is clamped so it can never go below zero.
    /// </summary>
    public void RecordChoice(int gateIndex, string choiceLabel, float pressureDelta)
    {
        string entry = "Gate " + gateIndex + ": " + choiceLabel;
        recordedChoices.Add(entry);

        harassmentPressure = Mathf.Max(0f, harassmentPressure + pressureDelta);

        Debug.Log("[ChoiceRecorder] " + entry + " | pressure = " + harassmentPressure);
    }

    /// <summary>
    /// Returns the current accumulated HarassmentPressure.
    /// </summary>
    public float GetHarassmentPressure()
    {
        return harassmentPressure;
    }

    /// <summary>
    /// Clears all recorded choices and resets HarassmentPressure so a new round
    /// starts from zero.
    /// </summary>
    public void ResetAll()
    {
        recordedChoices.Clear();
        harassmentPressure = 0f;
    }
}
