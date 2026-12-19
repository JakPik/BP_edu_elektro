/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InteractiveNodeStatesExt
 */

using UnityEngine;

/// <summary>
/// Provides extension methods for working with node component states.
/// </summary>
public static class InteractiveNodeStatesExt
{
    /// <summary>
    /// Converts a node component state into its corresponding display color.
    /// </summary>
    /// <param name="nodeState">Node component state to convert.</param>
    /// <returns>The color associated with the specified state.</returns>
    public static Color ToColor(this NodeComponentConectionStates nodeState)
    {
        switch (nodeState)
        {
            case NodeComponentConectionStates.PLACED_COMPONENT:
                return Color.white;
            case NodeComponentConectionStates.ACTIVE_OPEN_CIRCUIT:
                return new Color(1f,0.5f,0f); // orange collor
            case NodeComponentConectionStates.ACTIVE_CLOSED_CIRCUIT:
                return Color.blue;
            case NodeComponentConectionStates.PLACED_COMPONENT_LOCKED:
                return Color.red;
            case NodeComponentConectionStates.EMPTY:
            default:
                return new Color(0f,0f,0f); // black collor
        }
    }
}