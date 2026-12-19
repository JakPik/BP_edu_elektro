/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelTimeDTO
 */

[System.Serializable]
public class LevelTimeDTO
{
    public int hours;
    public int minutes;
    public int seconds;

    public LevelTimeDTO(LevelTime levelTime)
    {
        hours = levelTime.Hours;
        minutes = levelTime.Minutes;
        seconds = levelTime.Seconds;
    }

    public LevelTimeDTO()
    {
        hours = 0;
        minutes = 0;
        seconds = 0;
    }

    public LevelTime DTO_ToLevelTime()
    {
        return new LevelTime(seconds, minutes, hours);
    }
}