/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: IGrabbable
 */

using UnityEngine;

/// <summary>
/// Defines the contract for objects that support grabbing and releasing interactions.
/// </summary>
public interface IGrabbable
{
    /// <summary>
    /// Determines whether the object can be grabbed.
    /// </summary>
    /// <returns><see langword="true"/> if the object can be grabbed; otherwise, <see langword="false"/>.</returns>
    public bool CanGrab();

    /// <summary>
    /// Enables or disables grabbing of the object.
    /// </summary>
    /// <param name="locked">Indicates whether grabbing should be disabled.</param>
    public void LockGrab(bool locked);

    /// <summary>
    /// Handles grabbing or releasing the object.
    /// </summary>
    /// <param name="grabbed">Indicates whether the object is being grabbed or released.</param>
    /// <param name="caller">Object initiating the grab interaction.</param>
    public void OnGrab(bool grabbed, GameObject caller);

    /// <summary>
    /// Gets the interaction label displayed for the grab action.
    /// </summary>
    /// <returns>A label describing the available grab or release action.</returns>
    public string GetGrabbableLable();
}