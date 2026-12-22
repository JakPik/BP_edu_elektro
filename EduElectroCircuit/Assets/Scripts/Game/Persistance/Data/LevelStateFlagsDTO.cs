/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelStateFlagsDTO
 */

/// <summary>
/// Stores level availability and completion flags in a serializable format.
/// </summary>
public class LevelStateFlagsDTO
{
    /// <summary>
    /// Indicates whether the level is locked.
    /// </summary>
    public bool locked;

    /// <summary>
    /// Indicates whether the level has been fully completed.
    /// </summary>
    public bool fullComplete;

    /// <summary>
    /// Initializes the level state flags with the specified lock state.
    /// </summary>
    /// <param name="locked">Determines whether the level is locked. Defaults to <see langword="true"/>.</param>
    public LevelStateFlagsDTO(bool locked = true)
    {
        this.locked = locked;
        fullComplete = false;
    }
}