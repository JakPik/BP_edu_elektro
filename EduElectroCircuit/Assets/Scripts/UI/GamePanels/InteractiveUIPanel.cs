/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InteractiveUIPanel
 */

using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Base class for interactive UI panels that allow interaction with UI elements
/// through world-space raycasts. Handles coordinate conversion and provides
/// shared interaction behavior and panel state management hooks.
/// </summary>
public abstract class InteractiveUIPanel: UIPanel, IInteractable
{
    protected Vector2 worldToPanel;
    protected UIButton currentUIElement;

    /// <summary>
    /// Calculates the scale factors required to convert world-space positions
    /// on the panel into UI panel coordinates.
    /// </summary>
    protected void SetLocalCoordConverion()
    {
        BoxCollider collider = display.GetComponent<BoxCollider>();

        float worldWidth = collider.size.x;
        float worldHeight = collider.size.y;

        Vector2 resolution = display.worldSpaceSize;

        float panelWidth = resolution.x;
        float panelHeight = resolution.y;

        worldToPanel.x = panelWidth / worldWidth;
        worldToPanel.y = panelHeight / worldHeight;
    }
    
    /// <summary>
    /// Converts a world-space hit position into UI panel coordinates.
    /// Returns null if the UI panel has not been initialized.
    /// </summary>
    /// <param name="worldHitPoint">The world-space position of the raycast hit.</param>
    /// <returns>The corresponding UI panel position, or null if unavailable.</returns>
    protected Vector2? GetPointOnPanel(Vector3 worldHitPoint)
    {
        IPanel panel = display.rootVisualElement.panel;

        if (panel == null)
            return null;

        Vector3 localPoint =
            display.transform.InverseTransformPoint(worldHitPoint);


        return new Vector2(
            localPoint.x * worldToPanel.x,
            localPoint.y * worldToPanel.y
        );
    }

    public virtual void OnInteract(bool resetInteraction = false)
    {
        if(currentUIElement != null) {
            currentUIElement.ButtonInteraction(this);
        }
    }

    public string GetInteractionLabel() => "Stisknout";

    public virtual bool CanInteract() => currentUIElement != null;

    public virtual void DisplayInfo(bool display, RaycastHit hit = default)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Resets the state of the panel's interactive button.
    /// </summary>
    protected abstract void PanelButtonReset();

    /// <summary>
    /// Saves the current state of the panel's interactive button.
    /// </summary>
    protected abstract void PanelButtonSave();

    /// <summary>
    /// Restores the saved state of the panel's interactive button.
    /// </summary>
    protected abstract void PanelButtonReload();

    /// <summary>
    /// Handles room commands directed to the panel's associated room.
    /// </summary>
    /// <param name="event">The room command event to process.</param>
    protected abstract void OnRoomCommand(RoomCommandEvent @event);
}

