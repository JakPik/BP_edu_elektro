/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GameDataChangeEventChannel
 */

using UnityEngine;

/// <summary>
/// Defines an event channel for broadcasting circuit active state events.
/// </summary>
[CreateAssetMenu(fileName = "GameDataChangeEventChannel", menuName = "Events/GameDataChangeChannel")]
public class GameDataChangeEventChannel : GenericVoidEventChannel
{
}