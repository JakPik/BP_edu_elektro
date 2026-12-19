/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DifficultyData
 */

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Stores evaluation data for a specific level difficulty, including room grades,
/// time performance, and the overall evaluation grade.
/// </summary>
[Serializable]
public class DifficultyData
{
    /// <summary>
    /// Indicates whether this difficulty has been awarded a star.
    /// </summary>
    public bool Star {get; private set;} = false;

    /// <summary>
    /// Evaluation grade based on the completion time for this difficulty.
    /// </summary>
    public EvaluationGrade TimeGrade {get; private set;} = EvaluationGrade.F;

    /// <summary>
    /// Time taken to complete this difficulty.
    /// </summary>
    public LevelTime LevelTime {get; private set;} = null;

    /// <summary>
    /// Evaluation grades achieved in individual rooms of this difficulty.
    /// </summary>
    public EvaluationGrade[] RoomGrades {get; private set;}

    /// <summary>
    /// Average evaluation grade across all rooms in this difficulty.
    /// </summary>
    public EvaluationGrade RoomsGrade {get; private set;} = EvaluationGrade.F;

    /// <summary>
    /// Overall evaluation grade for this difficulty, based on room and time performance.
    /// </summary>
    public EvaluationGrade DifficultyGrade {get; private set;} = EvaluationGrade.F;

    /// <summary>
    /// Initializes evaluation data with default values indicating that no evaluation is available.
    /// </summary>
    public DifficultyData()
    {
        TimeGrade = EvaluationGrade.N_A;
        LevelTime = null;

        RoomGrades = null;
        RoomsGrade = EvaluationGrade.N_A;;

        DifficultyGrade = EvaluationGrade.N_A;;
    }

    /// <summary>
    /// Initializes evaluation data using the completion time and individual room grades
    /// for this difficulty. Calculates the average room grade, overall evaluation grade,
    /// and star status.
    /// </summary>
    /// <param name="dateTime">Completion time for this difficulty.</param>
    /// <param name="roomGrades">Evaluation grades achieved in individual rooms.</param>
    public DifficultyData(DateTime dateTime, EvaluationGrade[] roomGrades)
    {
        TimeGrade = EvaluationGrade.S;
        LevelTime = new LevelTime(dateTime.Second, dateTime.Minute, dateTime.Hour);

        RoomGrades = roomGrades;
        RoomsGrade = LevelEvaluation.GetGradeAverage(roomGrades);

        DifficultyGrade = LevelEvaluation.GetGradeAverage(roomGrades, EvaluationGrade.S);

        Star = RoomsGrade == EvaluationGrade.S;
    }

    /// <summary>
    /// Initializes evaluation data using the specified evaluation values for this difficulty.
    /// </summary>
    /// <param name="star">Indicates whether this difficulty has been awarded a star.</param>
    /// <param name="timeGrade">Evaluation grade based on completion time.</param>
    /// <param name="levelTime">Time taken to complete this difficulty.</param>
    /// <param name="roomGrades">Evaluation grades achieved in individual rooms.</param>
    /// <param name="roomsGrade">Average evaluation grade across all rooms.</param>
    /// <param name="difficultyGrade">Overall evaluation grade for this difficulty.</param>
    public DifficultyData(
        bool star,
        EvaluationGrade timeGrade,
        LevelTime levelTime,
        EvaluationGrade[] roomGrades,
        EvaluationGrade roomsGrade,
        EvaluationGrade difficultyGrade
    ) {
        Star = star;
        TimeGrade = timeGrade;
        LevelTime = levelTime;

        RoomGrades = roomGrades;
        RoomsGrade = roomsGrade;

        DifficultyGrade = difficultyGrade;
    }

    /// <summary>
    /// Converts the individual room grades for this difficulty into a comma-separated string.
    /// </summary>
    /// <returns>A comma-separated string containing the display values of all room grades.</returns>
    public string GetRoomGradesToString()
    {
        List<string> items = RoomGrades.Select(x => x.ToDisplayString()).ToList();
        return string.Join(", ", items);
    }

    /// <summary>
    /// Gets the formatted completion time for this difficulty.
    /// </summary>
    /// <returns>The formatted completion time.</returns>
    public string GetTimeToString() => LevelTime.Time;

    /// <summary>
    /// Sets whether this difficulty has been awarded a star.
    /// </summary>
    /// <param name="star">Indicates whether the star should be awarded.</param>
    public void SetStart(bool star) => Star = star;

    /// <summary>
    /// Sets the overall evaluation grade for this difficulty.
    /// </summary>
    /// <param name="grade">New overall evaluation grade.</param>
    public void SetDifficultyGrade(EvaluationGrade grade) => DifficultyGrade = grade;

    /// <summary>
    /// Sets the average room evaluation grade for this difficulty.
    /// </summary>
    /// <param name="grade">New average room evaluation grade.</param>
    public void SetRoomsGrade(EvaluationGrade grade) => RoomsGrade = grade;

    /// <summary>
    /// Sets the evaluation grade based on the completion time for this difficulty.
    /// </summary>
    /// <param name="grade">New time evaluation grade.</param>
    public void SetTimeGrade(EvaluationGrade grade) => TimeGrade = grade;

    /// <summary>
    /// Updates individual room grades when the new grades represent an improvement.
    /// Initializes missing room grades to <see cref="EvaluationGrade.N_A"/> if the number of rooms changes.
    /// </summary>
    /// <param name="newRoomGrades">New room grades to compare with the stored grades.</param>
    public void ImproveRoomGrades(EvaluationGrade[] newRoomGrades)
    {
        if(RoomGrades.Length != newRoomGrades.Length)
        {
            RoomGrades = new EvaluationGrade[newRoomGrades.Length];
            Array.Fill(RoomGrades, EvaluationGrade.N_A);
        }
        for(int i = 0; i < RoomGrades.Length; i++)
        {
            if(LevelEvaluation.GetGradeImproved(RoomGrades[i], newRoomGrades[i]))
            {
                RoomGrades[i] = newRoomGrades[i];
            }
        }
    }

    /// <summary>
    /// Updates the stored completion time if the new completion time is better.
    /// </summary>
    /// <param name="newLevelData">Difficulty data containing the new completion time to compare.</param>
    public void ImproveTime(DifficultyData newLevelData)
    {
        if(LevelTime == null)
        {
            LevelTime = newLevelData.LevelTime;
        }
        else
        {
            LevelTime.ImproveTime(newLevelData.LevelTime);
        }
    }
}
