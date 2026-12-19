/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: CircuitActiveStateEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "CircuitActiveStateEventChannel", menuName = "Events/CircuitActiveStateEventChannel")]
public class CircuitActiveStateEventChannel : GenericEventChannel<CircuitActiveStateEvent>
{
}