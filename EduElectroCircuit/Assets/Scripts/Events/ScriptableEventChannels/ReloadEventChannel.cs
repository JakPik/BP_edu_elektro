/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ReloadEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "ReloadEventChannel", menuName = "Events/ReloadEventChannel")]
public class ReloadEventChannel : GenericEventChannel<ReloadEvent>
{
}