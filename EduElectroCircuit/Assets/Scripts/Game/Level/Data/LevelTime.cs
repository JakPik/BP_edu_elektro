/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelTime
 */


/// <summary>
/// Stores and manages a level's completion time.
/// </summary>
[System.Serializable]
public class LevelTime
{
    /// <summary>
    /// Number of hours in the completion time.
    /// </summary>
    public int Hours {get; private set;}

    /// <summary>
    /// Number of minutes in the completion time.
    /// </summary>
    public int Minutes {get; private set;}

    /// <summary>
    /// Number of seconds in the completion time.
    /// </summary>
    public int Seconds {get; private set;}

    /// <summary>
    /// Formatted representation of the completion time.
    /// </summary>
    public string Time {get; private set;}

    /// <summary>
    /// Initializes the completion time using the specified hours, minutes, and seconds.
    /// </summary>
    /// <param name="seconds">Number of seconds.</param>
    /// <param name="minutes">Number of minutes.</param>
    /// <param name="hours">Number of hours.</param>
    public LevelTime(int seconds, int minutes, int hours)
    {
        Seconds = seconds;
        Minutes = minutes;
        Hours = hours;

        FormatTimeString();
    }

    /// <summary>
    /// Replaces the stored completion time with the specified time
    /// and updates its formatted representation.
    /// </summary>
    /// <param name="newTime">New completion time.</param>
    public void ImproveTime(LevelTime newTime)
    {
        Hours = newTime.Hours;
        Minutes = newTime.Minutes;
        Seconds = newTime.Seconds;
        FormatTimeString();

    }

    /// <summary>
    /// Determines whether the specified completion time is an improvement
    /// over the stored time.
    /// </summary>
    /// <param name="newLevelTime">Completion time to compare with the stored time.</param>
    /// <returns>
    /// <see langword="true"/> if the specified time is shorter or no previous time is stored;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool GetTimeImproved(LevelTime newLevelTime)
    {
        if(GetIsNewTime()) return true;
        if(Hours > newLevelTime.Hours) return true;
        else if(Hours != newLevelTime.Hours) return false;

        if(Minutes > newLevelTime.Minutes) return true;
        else if(Minutes != newLevelTime.Minutes) return false;
            
        if(Seconds > newLevelTime.Seconds) return true;
        return false;
    }

    private bool GetIsNewTime()
    {
        if(Hours == 0 && Minutes == 0 && Seconds == 0) return true;
        return false;
    }

    private void FormatTimeString()
    {
        Time = "";
        if(Hours > 0) Time += Hours + "h ";
        if(Minutes > 0) Time += Minutes + "min ";
        if(Seconds > 0) Time += Seconds + "s ";
    }
}