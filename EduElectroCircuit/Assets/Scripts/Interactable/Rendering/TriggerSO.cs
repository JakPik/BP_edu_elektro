/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: TriggerSO
 */

using UnityEngine;

/// <summary>
/// Stores editor visualization settings for different trigger types,
/// including their colors and visibility in the Scene view.
/// </summary>
[CreateAssetMenu(fileName = "TriggerSO", menuName = "Utils/TriggerSO")]
public class TriggerSO : ScriptableObject
{
    /// <summary>
    /// Visualization settings for each configured trigger type.
    /// </summary>
    [SerializeField] public TriggerData[] triggerData;

    /// <summary>
    /// Loads the trigger settings asset from the Resources folder.
    /// </summary>
    /// <returns>The loaded <see cref="TriggerSO"/> asset, or <see langword="null"/> if it cannot be found.</returns>
    public static TriggerSO LoadTirggerSO()
    {
        TriggerSO triggerSO = Resources.Load<TriggerSO>("ScriptableObjects/Utils/TriggerSO");
        return triggerSO;
    }

    /// <summary>
    /// Retrieves the visualization settings associated with the specified trigger type.
    /// </summary>
    /// <param name="triggerType">Trigger type whose visualization settings are requested.</param>
    /// <returns>The matching trigger settings, or <see langword="null"/> if no matching entry exists.</returns>
    public TriggerData? GetTriggerData(TriggerType triggerType)
    {
        foreach (var data in triggerData)
        {
            if (data.triggerType == triggerType)
                return data;
        }
        return null;
    }
}
