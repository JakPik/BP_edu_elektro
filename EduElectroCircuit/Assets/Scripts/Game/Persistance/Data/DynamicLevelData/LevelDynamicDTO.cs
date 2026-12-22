/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelDynamicDTO
 */

using System;

/// <summary>
/// Stores a level's dynamic evaluation data in a serializable format,
/// including its overall grade and best results for each difficulty.
/// </summary>
[Serializable]
public class LevelDynamicDTO
{
    /// <summary>
    /// String representation of the overall level evaluation grade.
    /// </summary>
    public string levelGrade;

    /// <summary>
    /// Serialized best evaluation results for the easy difficulty.
    /// </summary>
    public DifficultyDTO bestEasyDifficultyScore;

    /// <summary>
    /// Serialized best evaluation results for the normal difficulty.
    /// </summary>
    public DifficultyDTO bestNormalDifficultyScore;

    /// <summary>
    /// Serialized best evaluation results for the hard difficulty.
    /// </summary>
    public DifficultyDTO bestHardDifficultyScore;

    /// <summary>
    /// Creates a serializable level data object from the specified dynamic evaluation data.
    /// </summary>
    /// <param name="levelDynamicData">Level evaluation data to serialize.</param>
    public LevelDynamicDTO(LevelDynamicData levelDynamicData)
    {
        levelGrade = levelDynamicData.LevelGrade.ToString();
        bestEasyDifficultyScore = new DifficultyDTO(levelDynamicData.BestEasyDifficultyScrore);
        bestNormalDifficultyScore = new DifficultyDTO(levelDynamicData.BestNormalDifficultyScore);
        bestHardDifficultyScore = new DifficultyDTO(levelDynamicData.BestHardDifficultyScore);
    }

    /// <summary>
    /// Initializes an empty level data object with default evaluation values.
    /// </summary>
    public LevelDynamicDTO()
    {
        levelGrade = EvaluationGrade.N_A.ToString();
        bestEasyDifficultyScore = new DifficultyDTO();
        bestNormalDifficultyScore = new DifficultyDTO();
        bestHardDifficultyScore = new DifficultyDTO();
    }

    /// <summary>
    /// Converts the serialized level data into a <see cref="LevelDynamicData"/> object.
    /// </summary>
    /// <returns>Level dynamic data reconstructed from this DTO.</returns>
    public LevelDynamicData DTO_ToLevelDynamicData()
    {
        return new LevelDynamicData(
            Enum.Parse<EvaluationGrade>(levelGrade),
            bestEasyDifficultyScore.DTO_ToDifficultyData(),
            bestNormalDifficultyScore.DTO_ToDifficultyData(),
            bestHardDifficultyScore.DTO_ToDifficultyData()
        );
    }
}