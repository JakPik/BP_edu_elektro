/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ReloadRequestEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "ReloadRequestEventChannel", menuName = "Events/ReloadRequestEventChannel")]
public class ReloadRequestEventChannel : GenericEventChannel<ReloadRequestEvent>
{
}