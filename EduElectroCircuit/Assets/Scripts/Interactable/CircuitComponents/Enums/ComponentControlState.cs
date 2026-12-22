/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ComponentControlState
 */

/// <summary>
/// Defines the possible control states of a circuit component.
/// </summary>
public enum ComponentControlState
{
    ACTIVE,
    INACTIVE,
    BROKEN,
    REPAIR,
    UNCHANGED
}