using System;

[System.Serializable]
public class LevelDynamicDTO
{
    public bool fullComplete;
    public bool locked;
    public string levelGrade;
    public DifficultyDTO bestEasyDifficultyScrore;
    public DifficultyDTO bestNormalDifficultyScore;
    public DifficultyDTO bestHardDifficultyScore;

    public LevelDynamicDTO(LevelDynamicData levelDynamicData)
    {
        fullComplete = levelDynamicData.FullComplete;
        locked = levelDynamicData.Locked;
        levelGrade = levelDynamicData.LevelGrade.ToString();
        bestEasyDifficultyScrore = new DifficultyDTO(levelDynamicData.BestEasyDifficultyScrore);
        bestNormalDifficultyScore = new DifficultyDTO(levelDynamicData.BestNormalDifficultyScore);
        bestHardDifficultyScore = new DifficultyDTO(levelDynamicData.BestHardDifficultyScore);
    }

    public LevelDynamicDTO()
    {
        fullComplete = false;
        locked = true;
        levelGrade = EvaluationGrade.N_A.ToString();
        bestEasyDifficultyScrore = new DifficultyDTO();
        bestNormalDifficultyScore = new DifficultyDTO();
        bestHardDifficultyScore = new DifficultyDTO();
    }

    public LevelDynamicDTO(bool locked)
    {
        fullComplete = false;
        this.locked = locked;
        levelGrade = EvaluationGrade.N_A.ToString();
        bestEasyDifficultyScrore = new DifficultyDTO();
        bestNormalDifficultyScore = new DifficultyDTO();
        bestHardDifficultyScore = new DifficultyDTO();
    }

    public LevelDynamicData DTO_ToLevelDynamicData()
    {
        return new LevelDynamicData(
            fullComplete,
            locked,
            Enum.Parse<EvaluationGrade>(levelGrade),
            bestEasyDifficultyScrore.DTO_ToDifficultyData(),
            bestNormalDifficultyScore.DTO_ToDifficultyData(),
            bestHardDifficultyScore.DTO_ToDifficultyData()
        );
    }
}