/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelTimeDTO
 */

/// <summary>
/// Stores completion time in a serializable format for saving and loading level data.
/// </summary>
[System.Serializable]
public class LevelTimeDTO
{
    /// <summary>
    /// Number of hours in the stored completion time.
    /// </summary>
    public int hours;

    /// <summary>
    /// Number of minutes in the stored completion time.
    /// </summary>
    public int minutes;

    /// <summary>
    /// Number of seconds in the stored completion time.
    /// </summary>
    public int seconds;

    /// <summary>
    /// Creates a serializable time object from the specified completion time.
    /// </summary>
    /// <param name="levelTime">Completion time to serialize.</param>
    public LevelTimeDTO(LevelTime levelTime)
    {
        hours = levelTime.Hours;
        minutes = levelTime.Minutes;
        seconds = levelTime.Seconds;
    }

    /// <summary>
    /// Initializes the time values to zero.
    /// </summary>
    public LevelTimeDTO()
    {
        hours = 0;
        minutes = 0;
        seconds = 0;
    }

    /// <summary>
    /// Converts the stored time values into a <see cref="LevelTime"/> object.
    /// </summary>
    /// <returns>Level time data reconstructed from this DTO.</returns>
    public LevelTime DTO_ToLevelTime()
    {
        return new LevelTime(seconds, minutes, hours);
    }
}