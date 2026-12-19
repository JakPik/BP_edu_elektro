/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: NodeStateChangeEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "NodeStateChangeEventChannel", menuName = "Events/NodeStateChangeEventChannel")]
public class NodeStateChangeEventChannel : GenericEventChannel<NodeStateChange>
{
}