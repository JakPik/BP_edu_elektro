using System;

public static class LevelDifficultyExtension
{
    public static string ToDisplayString(LevelDifficulty difficulty)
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