/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelEvaluation
 */

using System;

/// <summary>
/// Provides methods for calculating and comparing evaluation grades.
/// </summary>
public static class LevelEvaluation
{
    /// <summary>
    /// Calculates a room grade based on the number of circuit activations,
    /// room reloads, and the minimum required number of activations.
    /// </summary>
    /// <param name="NOA">Number of times a circuit has been activated within the room.</param>
    /// <param name="NOR">Number of times the player has reloaded the room.</param>
    /// <param name="minimum">Minimum number of circuit activations required within the room.</param>
    /// <returns>The calculated evaluation grade.</returns>
    public static EvaluationGrade GetRoomGrade(int NOA, int NOR, int minimum) => (2 * (NOA - minimum) + NOR) switch
    {
        0 => EvaluationGrade.S,
        <= 3 => EvaluationGrade.A,
        <= 6 => EvaluationGrade.B,
        <= 9 => EvaluationGrade.C,
        <= 12 => EvaluationGrade.D,
        <= 15 => EvaluationGrade.E,
        _ => EvaluationGrade.F
    };

    /// <summary>
    /// Calculates the average evaluation grade from a list of grades,
    /// optionally including an additional time grade.
    /// </summary>
    /// <param name="gradesList">Array of evaluation grades to average.</param>
    /// <param name="timeGrade">
    /// Optional time grade included in the average. If <see langword="null"/>,
    /// it is excluded from the calculation.
    /// </param>
    /// <returns>The rounded average evaluation grade. Values corresponding to
    /// <see cref="EvaluationGrade.N_A"/> are returned as <see cref="EvaluationGrade.F"/>.</returns>
    public static EvaluationGrade GetGradeAverage(EvaluationGrade[] gradesList, EvaluationGrade? timeGrade = null)
    {
        int total = 0;
        if(timeGrade != null) total = (int)timeGrade;
        foreach(EvaluationGrade value in gradesList)
        {
            total += (int)value;
        }
        float sum = total / (gradesList.Length + (timeGrade == null? 0f:1f));
        if(sum == 1) return EvaluationGrade.S;
        else if(sum <= 1.5) return EvaluationGrade.A;

        int grade = (int)Math.Round(sum, MidpointRounding.AwayFromZero);
        EvaluationGrade evaluationGrade = (EvaluationGrade)grade;
        return evaluationGrade == EvaluationGrade.N_A? EvaluationGrade.F: evaluationGrade;
    }

    /// <summary>
    /// Determines whether a new evaluation grade represents an improvement
    /// compared to an previous grade.
    /// </summary>
    /// <param name="gradeOld">Previous evaluation grade.</param>
    /// <param name="gradeNew">New evaluation grade.</param>
    /// <returns><see langword="true"/> if the new grade is better than the previous grade; otherwise, <see langword="false"/>.</returns>
    public static bool GetGradeImproved(EvaluationGrade gradeOld, EvaluationGrade gradeNew) 
        => (int)gradeOld > (int)gradeNew;
}