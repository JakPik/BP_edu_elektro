/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: NodeComponentConectionStates
 */

/// <summary>
/// Defines the possible states of a node based on its state and associated component.
/// </summary>
public enum NodeComponentConectionStates
{
    EMPTY,
    PLACED_COMPONENT,
    ACTIVE_OPEN_CIRCUIT,
    ACTIVE_CLOSED_CIRCUIT,
    PLACED_COMPONENT_LOCKED
}