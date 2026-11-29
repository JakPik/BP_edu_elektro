[System.Serializable]
public class LevelTimeDTO
{
    public int hours;
    public int minutes;
    public int seconds;

    public LevelTimeDTO(LevelTime levelTime)
    {
        hours = levelTime.GetHours();
        minutes = levelTime.GetMinutes();
        seconds = levelTime.GetSeconds();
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