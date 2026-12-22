/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: UIPanel
 */

using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Base class for UI panels that respond to VFX quality changes
/// and display data through a UI document.
/// </summary>
public abstract class UIPanel : VFXLevelEventHandler
{
    /// <summary>
    /// UI document containing the panel's visual elements.
    /// </summary>
    [SerializeField] protected UIDocument display;

    /// <summary>
    /// Updates the panel's contents using the supplied data.
    /// </summary>
    /// <typeparam name="T">The type of data to display.</typeparam>
    /// <param name="data">Data used to update the panel.</param>
    /// <returns>True if the data was successfully processed; otherwise, false.</returns>
    public abstract bool SetData<T>(T data);    
}