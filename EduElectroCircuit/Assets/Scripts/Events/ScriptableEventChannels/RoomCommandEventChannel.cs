/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomCommandEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "RoomCommandEventChannel", menuName = "Events/RoomCommandEventChannel")]
public class RoomCommandEventChannel : GenericEventChannel<RoomCommandEvent>
{
}