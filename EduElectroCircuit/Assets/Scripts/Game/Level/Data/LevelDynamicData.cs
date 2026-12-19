/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelDynamicData
 */

/// <summary>
/// Stores and manages a level's evaluation data for each difficulty.
/// Tracks indicators of improvements in evaluation results.
/// </summary>
public class LevelDynamicData
{
    /// <summary>
    /// Indicates whether the completion time improved during the most recent update.
    /// </summary>
    public bool TimeImporved {get; private set;}

    /// <summary>
    /// Indicates whether the average room grade improved during the most recent update.
    /// </summary>
    public bool RoomsGradeImproved {get; private set;}

    /// <summary>
    /// Indicates whether the overall difficulty grade improved during the most recent update.
    /// </summary>
    public bool DifficultyGradeImproved {get; private set;}

    /// <summary>
    /// Overall level grade, calculated as the average of the best grades achieved across all difficulties.
    /// </summary>
    public EvaluationGrade LevelGrade {get; private set;}

    /// <summary>
    /// Best recorded evaluation results for the easy difficulty.
    /// </summary>
    public DifficultyData BestEasyDifficultyScrore {get; private set;}

    /// <summary>
    /// Best recorded evaluation results for the normal difficulty.
    /// </summary>
    public DifficultyData BestNormalDifficultyScore {get; private set;}

    /// <summary>
    /// Best recorded evaluation results for the hard difficulty.
    /// </summary>
    public DifficultyData BestHardDifficultyScore {get; private set;}

    /// <summary>
    /// Initializes the level's evaluation data with the specified overall grade
    /// and best results for each difficulty.
    /// </summary>
    /// <param name="levelGrade">Initial overall level grade.</param>
    /// <param name="bestEasyDifficultyScrore">Best recorded results for the easy difficulty.</param>
    /// <param name="bestNormalDifficultyScore">Best recorded results for the normal difficulty.</param>
    /// <param name="bestHardDifficultyScore">Best recorded results for the hard difficulty.</param>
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

    /// <summary>
    /// Updates the best evaluation results for the specified difficulty,
    /// recalculates the overall level grade, and saves the updated data.
    /// Marks the level as fully completed if its overall grade reaches S.
    /// </summary>
    /// <param name="levelDifficulty">Difficulty whose evaluation data should be updated.</param>
    /// <param name="currentLevelData">New evaluation results to compare with the stored results.</param>
    /// <param name="dataID">Identifier used to access and save the level's data.</param>
    /// <param name="fullComplete">Indicates whether the level has already been marked as fully completed.</param>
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

    /// <summary>
    /// Gets the improvement indicators from the most recent level data update.
    /// </summary>
    /// <returns>An object containing the time, room grade, and difficulty grade improvement indicators.</returns>
    public LevelImprovements GetLevelImprovements() => new LevelImprovements(TimeImporved, RoomsGradeImproved, DifficultyGradeImproved);
}