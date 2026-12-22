/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: IInteractable
 */

using UnityEngine;

/// <summary>
/// Defines the contract for objects that support user interaction and information display.
/// </summary>
public interface IInteractable
{
    /// <summary>
    /// Handles interaction with the object.
    /// </summary>
    /// <param name="resetInteraction">
    /// If <see langword="true"/>, resets the interaction; otherwise, performs the interaction.
    /// </param>
    void OnInteract(bool resetInteraction = false);

    /// <summary>
    /// Determines whether the object can be interacted with.
    /// </summary>
    /// <returns><see langword="true"/> if interaction is allowed; otherwise, <see langword="false"/>.</returns>
    bool CanInteract();

    /// <summary>
    /// Handles displaying additional information about the object.
    /// </summary>
    /// <param name="display">Indicates whether information should be displayed.</param>
    /// <param name="hit">Raycast information associated with the interaction.</param>
    void DisplayInfo(bool display, RaycastHit hit = new RaycastHit());

    /// <summary>
    /// Gets the interaction label displayed to the user.
    /// </summary>
    /// <returns>The label describing the available interaction.</returns>
    string GetInteractionLabel();
}
