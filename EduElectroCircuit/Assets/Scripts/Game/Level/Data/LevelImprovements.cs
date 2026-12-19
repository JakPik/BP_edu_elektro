/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelImprovements
 */

/// <summary>
/// Stores indicators of improvements in a level's evaluation results.
/// </summary>
public struct LevelImprovements
{
    /// <summary>
    /// Indicates whether the completion time improved.
    /// </summary>
    public bool timeImporved;

    /// <summary>
    /// Indicates whether the average room grade improved.
    /// </summary>
    public bool roomsGradeImproved;

    /// <summary>
    /// Indicates whether the overall difficulty grade improved.
    /// </summary>
    public bool difficultyGradeImproved;

    /// <summary>
    /// Initializes the improvement indicators with the specified values.
    /// </summary>
    /// <param name="timeImporved">Whether the completion time improved.</param>
    /// <param name="roomsGradeImproved">Whether the average room grade improved.</param>
    /// <param name="difficultyGradeImproved">Whether the overall difficulty grade improved.</param>
    public LevelImprovements(bool timeImporved, bool roomsGradeImproved, bool difficultyGradeImproved)
    {
        this.timeImporved = timeImporved;
        this.roomsGradeImproved = roomsGradeImproved;
        this.difficultyGradeImproved = difficultyGradeImproved;
    }
}