public class LevelDynamicData
{
    public bool TimeImporved {get; private set;}
    public bool RoomsGradeImproved {get; private set;}
    public bool DifficultyGradeImproved {get; private set;}

    public EvaluationGrade LevelGrade {get; private set;}
    public DifficultyData BestEasyDifficultyScrore {get; private set;}
    public DifficultyData BestNormalDifficultyScore {get; private set;}
    public DifficultyData BestHardDifficultyScore {get; private set;}

    public LevelDynamicData(
        EvaluationGrade levelGrade,
        DifficultyData bestEasyDifficultyScrore,
        DifficultyData bestNormalDifficultyScore,
        DifficultyData bestHardDifficultyScore
    ) {
        LevelGrade = levelGrade;
        BestEasyDifficultyScrore = bestEasyDifficultyScrore;
        BestNormalDifficultyScore = bestNormalDifficultyScore;
        BestHardDifficultyScore = bestHardDifficultyScore;
    }

    public void UpdateLevelData(LevelDifficulty levelDifficulty, DifficultyData currentLevelData, string dataID, bool fullComplete)
    {
        switch(levelDifficulty)
        {
            case LevelDifficulty.EASY:
                UpdateLevelData(BestEasyDifficultyScrore, currentLevelData);
                break;
            case LevelDifficulty.NORMAL:
                UpdateLevelData(BestNormalDifficultyScore, currentLevelData);
                break;
            case LevelDifficulty.HARD:
                UpdateLevelData(BestHardDifficultyScore, currentLevelData);
                break;
        }
        EvaluationGrade[] difficultyGrades = {
            BestEasyDifficultyScrore.DifficultyGrade,
            BestNormalDifficultyScore.DifficultyGrade,
            BestHardDifficultyScore.DifficultyGrade
        };
        LevelGrade = LevelEvaluation.GetGradeAverage(difficultyGrades);
        if(LevelGrade == EvaluationGrade.S && !fullComplete)
        {
            LevelStateFlagsDTO levelStateFlags = JsonManager.LoadLevelStateFlags(dataID);
            levelStateFlags.fullComplete = true;
            JsonManager.SaveLevelStateFlags(levelStateFlags, dataID);
        }

        JsonManager.SaveLevelPersistenceData(
            new LevelDynamicDTO(this),
            dataID
        );
    }

    
    private void UpdateLevelData(DifficultyData levelData, DifficultyData currentLevelData)
    {
        DifficultyGradeImproved = false;
        RoomsGradeImproved = false;
        TimeImporved = false;

        if(LevelEvaluation.GetGradeImproved(levelData.DifficultyGrade, currentLevelData.DifficultyGrade))
        {
            DifficultyGradeImproved = true;
            levelData.SetDifficultyGrade(currentLevelData.DifficultyGrade);
        }

        if(!levelData.Star && levelData.DifficultyGrade == EvaluationGrade.S)
        {
            levelData.SetStart(true);
        }

        if(LevelEvaluation.GetGradeImproved(levelData.RoomsGrade, currentLevelData.RoomsGrade))
        {
            RoomsGradeImproved = true;
            levelData.SetRoomsGrade(currentLevelData.RoomsGrade);
        }

        if(LevelEvaluation.GetGradeImproved(levelData.TimeGrade, currentLevelData.TimeGrade))
        {
            TimeImporved = true;
            levelData.SetTimeGrade(currentLevelData.TimeGrade);
        }

        if(levelData?.LevelTime.GetTimeImproved(currentLevelData.LevelTime) ?? true)
        {
            levelData.ImproveTime(currentLevelData);
        }

        if(RoomsGradeImproved)
        {
            levelData.ImproveRoomGrades(currentLevelData.RoomGrades);
        } 
    }

    public LevelImprovements GetLevelImprovements() => new LevelImprovements(TimeImporved, RoomsGradeImproved, DifficultyGradeImproved);
}