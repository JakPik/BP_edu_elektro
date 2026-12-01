using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class DifficultyData
{
    public bool Star {get; private set;} = false;
    public EvaluationGrade TimeGrade {get; private set;} = EvaluationGrade.F;
    public LevelTime LevelTime {get; private set;} = null;

    public EvaluationGrade[] RoomGrades {get; private set;}
    public EvaluationGrade RoomsGrade {get; private set;} = EvaluationGrade.F;

    public EvaluationGrade DifficultyGrade {get; private set;} = EvaluationGrade.F;

    public DifficultyData()
    {
        TimeGrade = EvaluationGrade.N_A;
        LevelTime = null;

        RoomGrades = null;
        RoomsGrade = EvaluationGrade.N_A;;

        DifficultyGrade = EvaluationGrade.N_A;;
    }

    public DifficultyData(DateTime dateTime, EvaluationGrade[] roomGrades)
    {
        TimeGrade = EvaluationGrade.S;
        LevelTime = new LevelTime(dateTime.Second, dateTime.Minute, dateTime.Hour);

        RoomGrades = roomGrades;
        RoomsGrade = LevelEvaluation.GetGradeAverage(roomGrades);

        DifficultyGrade = LevelEvaluation.GetGradeAverage(roomGrades, EvaluationGrade.S);

        Star = RoomsGrade == EvaluationGrade.S;
    }

    public DifficultyData(
        bool star,
        EvaluationGrade timeGrade,
        LevelTime levelTime,
        EvaluationGrade[] roomGrades,
        EvaluationGrade roomsGrade,
        EvaluationGrade difficultyGrade
    ) {
        Star = star;
        TimeGrade = timeGrade;
        LevelTime = levelTime;

        RoomGrades = roomGrades;
        RoomsGrade = roomsGrade;

        DifficultyGrade = difficultyGrade;
    }

    public string GetRoomGradesToString()
    {
        List<string> items = RoomGrades.Select(x => EvaluationGradeExtensions.ToDisplayString(x)).ToList();
        return string.Join(", ", items);
    }

    public EvaluationGrade[] GetRoomGrades() => RoomGrades;

    public string GetTimeToString() => LevelTime.GetTime();
    public LevelTime GetTime() => LevelTime;

    public void SetStart(bool star) => Star = star;
    public void SetDifficultyGrade(EvaluationGrade grade) => DifficultyGrade = grade;
    public void SetRoomsGrade(EvaluationGrade grade) => RoomsGrade = grade;
    public void SetTimeGrade(EvaluationGrade grade) => TimeGrade = grade;
    public void ImproveRoomGrades(EvaluationGrade[] newRoomGrades)
    {
        if(RoomGrades.Length != newRoomGrades.Length)
        {
            RoomGrades = new EvaluationGrade[newRoomGrades.Length];
            Array.Fill(RoomGrades, EvaluationGrade.N_A);
        }
        for(int i = 0; i < RoomGrades.Length; i++)
        {
            if(LevelEvaluation.GetGradeImproved(RoomGrades[i], newRoomGrades[i]))
            {
                RoomGrades[i] = newRoomGrades[i];
            }
        }
    }

    public void ImproveTime(DifficultyData newLevelData)
    {
        if(LevelTime == null)
        {
            LevelTime = newLevelData.GetTime();
        }
        else
        {
            LevelTime.ImproveTime(newLevelData.GetTime());
        }
    }
}
