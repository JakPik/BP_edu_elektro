/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: TriggerDrawTool
 */

using UnityEngine;

/// <summary>
/// Provides methods for drawing trigger gizmos in the Unity Editor
/// using visualization settings defined for each trigger type.
/// </summary>
public static class TriggerDrawTool
{
    private static TriggerSO _instance;
    private static TriggerSO Instance
    {
        get
        {
            if (_instance == null)
                _instance = TriggerSO.LoadTirggerSO();
            return _instance;
        }
    }

    /// <summary>
    /// Draws a filled cube and its outline at the specified position
    /// using the visualization settings associated with the trigger type.
    /// Drawing is performed only when enabled in the trigger settings.
    /// </summary>
    /// <param name="triggerType">Type of trigger determining the visualization settings.</param>
    /// <param name="center">Center position of the trigger gizmo.</param>
    /// <param name="size">Size of the trigger gizmo.</param>
    public static void DrawTriggerGizmos(TriggerType triggerType, Vector3 center, Vector3 size)
    {
        var triggerData = Instance.GetTriggerData(triggerType);
        if (triggerData != null && triggerData.Value.showInEditor)
        {
            Gizmos.color = triggerData.Value.boxColor;
            Gizmos.DrawCube(center, size);

            Gizmos.color = triggerData.Value.borderColor;
            Gizmos.DrawWireCube(center, size);
        }
    }
}