/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DifficultyDTO
 */

using System;
using System.Collections.Generic;

/// <summary>
/// Stores difficulty evaluation data in a serializable format
/// for saving and loading level progress.
/// </summary>
[Serializable]
public class DifficultyDTO
{
    /// <summary>
    /// Indicates whether the difficulty has been awarded a star.
    /// </summary>
    public bool star;

    /// <summary>
    /// String representation of the time evaluation grade.
    /// </summary>
    public string timeGrade;

    /// <summary>
    /// Serialized completion time data.
    /// </summary>
    public LevelTimeDTO levelTimeDTO;

    /// <summary>
    /// String representations of the evaluation grades achieved in individual rooms.
    /// </summary>
    public List<string> roomGrades;

    /// <summary>
    /// String representation of the average evaluation grade across all rooms.
    /// </summary>
    public string roomsGrade;

    /// <summary>
    /// String representation of the overall evaluation grade for this difficulty.
    /// </summary>
    public string difficultyGrade;

    /// <summary>
    /// Creates a serializable difficulty data object from the specified evaluation data.
    /// </summary>
    /// <param name="difficultyData">Difficulty evaluation data to serialize.</param>
    public DifficultyDTO(DifficultyData difficultyData)
    {
        star = difficultyData.Star;
        timeGrade = difficultyData.TimeGrade.ToString();
        levelTimeDTO = new LevelTimeDTO(difficultyData.LevelTime);
        EvaluationGradeArrayToStringList(difficultyData.RoomGrades);
        roomsGrade = difficultyData.RoomsGrade.ToString();
        difficultyGrade = difficultyData.DifficultyGrade.ToString();
    }

    /// <summary>
    /// Initializes an empty difficulty data object with default evaluation values.
    /// </summary>
    public DifficultyDTO()
    {
        star = false;
        timeGrade = EvaluationGrade.N_A.ToString();
        levelTimeDTO = new LevelTimeDTO();
        roomGrades = new List<string>();
        roomsGrade = EvaluationGrade.N_A.ToString();
        difficultyGrade = EvaluationGrade.N_A.ToString();
    }

    /// <summary>
    /// Converts the serialized difficulty data into a <see cref="DifficultyData"/> object.
    /// </summary>
    /// <returns>Difficulty evaluation data reconstructed from this DTO.</returns>
    public DifficultyData DTO_ToDifficultyData()
    {
        return new DifficultyData(
            star,
            Enum.Parse<EvaluationGrade>(timeGrade),
            levelTimeDTO.DTO_ToLevelTime(),
            StringListToEvaluationGradeArray(),
            Enum.Parse<EvaluationGrade>(roomsGrade),
            Enum.Parse<EvaluationGrade>(difficultyGrade)
        );
    }

    private EvaluationGrade[] StringListToEvaluationGradeArray()
    {
        List<EvaluationGrade> evaluationGrades = new List<EvaluationGrade>();
        foreach(string grade in roomGrades)
        {
            evaluationGrades.Add(Enum.Parse<EvaluationGrade>(grade));
        }
        return evaluationGrades.ToArray();
    }

    private void EvaluationGradeArrayToStringList(EvaluationGrade[] evaluationGrades)
    {
        roomGrades = new List<string>();
        foreach(EvaluationGrade grade in evaluationGrades)
        {
            roomGrades.Add(grade.ToString());
        }
    }
}