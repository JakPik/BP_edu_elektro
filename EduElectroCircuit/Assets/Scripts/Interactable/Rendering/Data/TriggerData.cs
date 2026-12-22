/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: TriggerData
 */
using System;
using UnityEngine;

/// <summary>
/// Stores the visualization settings for a specific trigger type.
/// </summary>
[Serializable]
public struct TriggerData
{
    /// <summary>
    /// Type of trigger these settings apply to.
    /// </summary>
    public TriggerType triggerType;

    /// <summary>
    /// Color used to fill the trigger gizmo.
    /// </summary>
    public Color boxColor;

    /// <summary>
    /// Color used to draw the trigger gizmo outline.
    /// </summary>
    public Color borderColor;

    /// <summary>
    /// Indicates whether the trigger gizmo is visible in the Unity Editor.
    /// </summary>
    public bool showInEditor;
}