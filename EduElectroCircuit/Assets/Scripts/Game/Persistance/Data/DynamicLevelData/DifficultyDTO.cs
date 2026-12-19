/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DifficultyDTO
 */

using System;
using System.Collections.Generic;

[Serializable]
public class DifficultyDTO
{
    public bool star;
    public string timeGrade;
    public LevelTimeDTO levelTimeDTO;
    public List<string> roomGrades;
    public string roomsGrade;
    public string difficultyGrade;

    public DifficultyDTO(DifficultyData difficultyData)
    {
        star = difficultyData.Star;
        timeGrade = difficultyData.TimeGrade.ToString();
        levelTimeDTO = new LevelTimeDTO(difficultyData.LevelTime);
        EvaluationGradeArrayToStringList(difficultyData.RoomGrades);
        roomsGrade = difficultyData.RoomsGrade.ToString();
        difficultyGrade = difficultyData.DifficultyGrade.ToString();
    }

    public DifficultyDTO()
    {
        star = false;
        timeGrade = EvaluationGrade.N_A.ToString();
        levelTimeDTO = new LevelTimeDTO();
        roomGrades = new List<string>();
        roomsGrade = EvaluationGrade.N_A.ToString();
        difficultyGrade = EvaluationGrade.N_A.ToString();
    }

    public DifficultyData DTO_ToDifficultyData()
    {
        return new DifficultyData(
            star,
            Enum.Parse<EvaluationGrade>(timeGrade),
            levelTimeDTO.DTO_ToLevelTime(),
            StringListToEvaluationGradeArray(),
            Enum.Parse<EvaluationGrade>(roomsGrade),
            Enum.Parse<EvaluationGrade>(difficultyGrade)
        );
    }

    private EvaluationGrade[] StringListToEvaluationGradeArray()
    {
        List<EvaluationGrade> evaluationGrades = new List<EvaluationGrade>();
        foreach(string grade in roomGrades)
        {
            evaluationGrades.Add(Enum.Parse<EvaluationGrade>(grade));
        }
        return evaluationGrades.ToArray();
    }

    private void EvaluationGradeArrayToStringList(EvaluationGrade[] evaluationGrades)
    {
        roomGrades = new List<string>();
        foreach(EvaluationGrade grade in evaluationGrades)
        {
            roomGrades.Add(grade.ToString());
        }
    }
}