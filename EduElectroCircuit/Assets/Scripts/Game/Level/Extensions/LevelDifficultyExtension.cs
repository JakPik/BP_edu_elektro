/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelDifficultyExtension
 */

using System;

/// <summary>
/// Provides extension and conversion methods for working with level difficulties.
/// </summary>
public static class LevelDifficultyExtension
{
    /// <summary>
    /// Converts a level difficulty into its corresponding Czech display string.
    /// </summary>
    /// <param name="difficulty">Level difficulty to convert.</param>
    /// <returns>The Czech display string associated with the specified difficulty, or an empty string if it is not recognized.</returns>
    public static string ToDisplayString(this LevelDifficulty difficulty)
    {
        switch(difficulty)
        {
            case LevelDifficulty.EASY:
                return "Lehká";
            case LevelDifficulty.NORMAL:
                return "Střední";
            case LevelDifficulty.HARD:
                return "Těžká";
            default:
                return "";
        }
    }

    /// <summary>
    /// Converts a string into a level difficulty.
    /// Accepts both enum names and Czech display strings.
    /// </summary>
    /// <param name="difficulty">String representation of the difficulty.</param>
    /// <returns>The corresponding <see cref="LevelDifficulty"/> value.</returns>
    /// <exception cref="Exception">
    /// Thrown when the specified string does not represent a valid difficulty.
    /// </exception>
    public static LevelDifficulty ToLevelDifficulty(string difficulty)
    {
        if(Enum.TryParse(difficulty, out LevelDifficulty levelDifficulty))
        {
            return levelDifficulty;
        }
        switch(difficulty)
        {
            case "Lehká":
                return LevelDifficulty.EASY;
            case "Střední":
                return LevelDifficulty.NORMAL;
            case "Těžká":
                return LevelDifficulty.HARD;
            default:
                throw new Exception("Not a valid difficulty for conversion");
        }
    }
}