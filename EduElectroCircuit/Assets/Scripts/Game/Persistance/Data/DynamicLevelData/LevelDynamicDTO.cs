using System;

[System.Serializable]
public class LevelDynamicDTO
{
    public string levelGrade;
    public DifficultyDTO bestEasyDifficultyScrore;
    public DifficultyDTO bestNormalDifficultyScore;
    public DifficultyDTO bestHardDifficultyScore;

    public LevelDynamicDTO(LevelDynamicData levelDynamicData)
    {
        levelGrade = levelDynamicData.LevelGrade.ToString();
        bestEasyDifficultyScrore = new DifficultyDTO(levelDynamicData.BestEasyDifficultyScrore);
        bestNormalDifficultyScore = new DifficultyDTO(levelDynamicData.BestNormalDifficultyScore);
        bestHardDifficultyScore = new DifficultyDTO(levelDynamicData.BestHardDifficultyScore);
    }

    public LevelDynamicDTO()
    {
        levelGrade = EvaluationGrade.N_A.ToString();
        bestEasyDifficultyScrore = new DifficultyDTO();
        bestNormalDifficultyScore = new DifficultyDTO();
        bestHardDifficultyScore = new DifficultyDTO();
    }

    public LevelDynamicData DTO_ToLevelDynamicData()
    {
        return new LevelDynamicData(
            Enum.Parse<EvaluationGrade>(levelGrade),
            bestEasyDifficultyScrore.DTO_ToDifficultyData(),
            bestNormalDifficultyScore.DTO_ToDifficultyData(),
            bestHardDifficultyScore.DTO_ToDifficultyData()
        );
    }
}