/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InteractionEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "InteractionEventChannel", menuName = "Events/InteractionEventChannel")]
public class InteractionEventChannel : GenericEventChannel<ButtonPressedEvent>
{
}