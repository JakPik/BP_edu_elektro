/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ValidationTypeLabels
 */

using System;

/// <summary>
/// Stores the labels used to represent the locked and unlocked states
/// of a validation panel.
/// </summary>
[Serializable]
public struct ValidationTypeLabels
{
    /// <summary>
    /// Label displayed when the validated node is locked.
    /// </summary>
    public string lockedStateLabel;

    /// <summary>
    /// Label displayed when the validated node is unlocked.
    /// </summary>
    public string unlockedStateLabel;
}