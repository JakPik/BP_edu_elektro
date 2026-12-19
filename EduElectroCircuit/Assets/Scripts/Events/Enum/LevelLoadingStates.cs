/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelLoadingStates
 */

/// <summary>
/// Defines the possible states of the level loading process.
/// </summary>
public enum LevelLoadingStates
{
    LOADING_START,
    LOADING_FINISHED,
    RELOAD_FINISHED,
    LOADING_DATA_TRANSFER
}