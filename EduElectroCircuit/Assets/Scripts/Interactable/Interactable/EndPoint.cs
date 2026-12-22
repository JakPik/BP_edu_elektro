/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: EndPoint
 */

using UnityEngine;

/// <summary>
/// Detects when the player enters the level endpoint trigger
/// and initiates level completion.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class EndPoint : ColliderDrawUtil
{
    /// <summary>
    /// Ends the current level when the player enters the trigger area.
    /// </summary>
    /// <param name="other">Collider of the object entering the trigger.</param>
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LevelControl.Instance.EndLevel();
        }
    }
}
