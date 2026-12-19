/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: NodeValidationEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "NodeValidationEventChannel", menuName = "Events/NodeValidationEventChannel")]
public class NodeValidationEventChannel : GenericEventChannel<NodeValidationEvent>
{
}