/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ReloadEvent
 */

using UnityEngine;

/// <summary>
/// Represents an event associated with a level loading or reloading process,
/// optionally containing spawn information.
/// </summary>
public class ReloadEvent : EventBaseType
{
    /// <summary>
    /// Current state of the level loading process.
    /// </summary>
    public LevelLoadingStates LoadingState;

    /// <summary>
    /// Transform defining the spawn position and orientation.
    /// </summary>
    public Transform SpawnTransform;

    /// <summary>
    /// Game object used as a reference for spawning.
    /// </summary>
    public GameObject SpawnReference;

    /// <summary>
    /// Initializes a new reload event with the specified loading state
    /// and optional spawn information.
    /// </summary>
    /// <param name="loadingState">State of the level loading process.</param>
    /// <param name="spawnTransform">Optional transform defining the spawn position and orientation.</param>
    /// <param name="spawnReference">Optional game object used as a spawn reference.</param>
    public ReloadEvent(LevelLoadingStates loadingState, Transform spawnTransform = null, GameObject spawnReference = null)
    {
        LoadingState = loadingState;
        SpawnTransform = spawnTransform;
        SpawnReference = spawnReference;
    }

    /// <summary>
    /// Returns a string representation of the spawn information.
    /// </summary>
    /// <returns>A string containing the spawn position and reference name, if available.</returns>
    public override string DisplayData()
    {
        return "(Spawn position: " + SpawnTransform?.position +
        ", Spawn Reference: " + SpawnReference?.name + ")";
    }
}