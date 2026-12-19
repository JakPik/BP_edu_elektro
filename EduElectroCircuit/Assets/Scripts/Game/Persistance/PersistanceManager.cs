/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelSPersistanceManagertaticDTO
 */

using System.Collections;
using UnityEngine;

public static class PersistanceManager
{
    private static GamePersistanceSO _gamePersistance;

    public static void InitPersistance()
    {
        if(_gamePersistance != null) return;
        _gamePersistance = Resources.Load<GamePersistanceSO>("ScriptableObjects/Game/GamePersistance");
    }

    public static IEnumerator LoadingLevel()
    {
        yield return _gamePersistance.LoadingLevel();
    }

    public static VFXLevel GetVFXLevel() => _gamePersistance.GetVFXLevel();

    public static void UpdateLevelData(DifficultyData currentLevelData)
    {
        _gamePersistance.UpdateLevelData(currentLevelData);
    }

    public static LevelImprovements GetLevelImprovements() => _gamePersistance.GetLevelImprovements();

    public static void SetLevelToLoad(LevelData levelData, LevelDifficulty levelDifficulty)
    {
        _gamePersistance.SetLevelToLoad(levelData, levelDifficulty);
    }

    public static void SetLoadLevel(bool continueLevel = false)
    {
        if(continueLevel)
        {
            _gamePersistance.SetContinueLevelToLoad();
        }
        else
        {
            _gamePersistance.SetLatestUnlockedLevelToLoad();
        }
    }

    public static string GetLevelIDToLoad() => _gamePersistance.GetLevelIDToLoad();

    public static (string levelName, string levelDescription) GetLevelDescriptor() => _gamePersistance.GetLevelDescriptor();

    public static LevelDifficulty GetLevelDifficulty() => _gamePersistance.GetLevelDifficulty();

    public static string GetLevelDifficultyDisplayValue() => _gamePersistance.GetLevelDifficulty().ToDisplayString();

    public static string GetContninueLevelID() => _gamePersistance.GetContninueLevelID();

    public static void OnLevelCompletion()
    {
        _gamePersistance.OnLevelCompletion();
    }

    public static string GetMainMenuID() => _gamePersistance.GetMainMenuID();

    public static GameDataDTO GetGameData() => _gamePersistance.GetGameData();

    public static void SaveGamedata(GameDataDTO gameDataDTO) => _gamePersistance.SaveGamedata(gameDataDTO);

    public static void RevertDefaultGameData() => _gamePersistance.RevertDefaultGameData();
}