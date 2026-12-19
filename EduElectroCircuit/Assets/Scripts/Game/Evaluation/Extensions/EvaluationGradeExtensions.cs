/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: EvaluationGradeExt
 */

/// <summary>
/// Provides extension methods for working with evaluation grades.
/// </summary>
public static class EvaluationGradeExt
{
    /// <summary>
    /// Converts an evaluation grade into its corresponding display string.
    /// </summary>
    /// <param name="grade">Evaluation grade to convert.</param>
    /// <returns>The display string associated with the specified grade, or an empty string if the grade is not recognized.</returns>
    public static string ToDisplayString(this EvaluationGrade grade)
    {
        return grade switch
        {
            EvaluationGrade.S => "S",
            EvaluationGrade.A => "A",
            EvaluationGrade.B => "B",
            EvaluationGrade.C => "C",
            EvaluationGrade.D => "D",
            EvaluationGrade.E => "E",
            EvaluationGrade.F => "F",
            EvaluationGrade.N_A => "N/A",
            _ => ""
        };
    }
}