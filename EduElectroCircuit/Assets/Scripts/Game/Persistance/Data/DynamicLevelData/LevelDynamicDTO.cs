/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelDynamicDTO
 */

using System;

[Serializable]
public class LevelDynamicDTO
{
    public string levelGrade;
    public DifficultyDTO bestEasyDifficultyScore;
    public DifficultyDTO bestNormalDifficultyScore;
    public DifficultyDTO bestHardDifficultyScore;

    public LevelDynamicDTO(LevelDynamicData levelDynamicData)
    {
        levelGrade = levelDynamicData.LevelGrade.ToString();
        bestEasyDifficultyScore = new DifficultyDTO(levelDynamicData.BestEasyDifficultyScrore);
        bestNormalDifficultyScore = new DifficultyDTO(levelDynamicData.BestNormalDifficultyScore);
        bestHardDifficultyScore = new DifficultyDTO(levelDynamicData.BestHardDifficultyScore);
    }

    public LevelDynamicDTO()
    {
        levelGrade = EvaluationGrade.N_A.ToString();
        bestEasyDifficultyScore = new DifficultyDTO();
        bestNormalDifficultyScore = new DifficultyDTO();
        bestHardDifficultyScore = new DifficultyDTO();
    }

    public LevelDynamicData DTO_ToLevelDynamicData()
    {
        return new LevelDynamicData(
            Enum.Parse<EvaluationGrade>(levelGrade),
            bestEasyDifficultyScore.DTO_ToDifficultyData(),
            bestNormalDifficultyScore.DTO_ToDifficultyData(),
            bestHardDifficultyScore.DTO_ToDifficultyData()
        );
    }
}