using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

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

    public static void SetLoadLevel()
    {
        _gamePersistance.SetLatestUnlockedLevelToLoad();
    }

    public static string GetLevelIDToLoad()
    {
        /*string levelID = _gamePersistance.GetCurLevelID();
        if(loadFromLevel && nextLevelID != null  && levelID.Contains(nextLevelID))
        {
            _gamePersistance.SetLevelDifficutly(LevelDifficulty.EASY);
        }*/
        return _gamePersistance.GetLevelIDToLoad();
    }

    public static (string levelName, string levelDescription) GetLevelDescriptor() => _gamePersistance.GetLevelDescriptor();

    public static LevelDifficulty GetLevelDifficulty() => _gamePersistance.GetLevelDifficulty();

    public static string GetLevelDifficultyDisplayValue() => LevelDifficultyExtension.ToDisplayString(_gamePersistance.GetLevelDifficulty());

    public static void OnLevelCompletion()
    {
        _gamePersistance.OnLevelCompletion();
    }

    public static string GetMainMenuID() => _gamePersistance.GetMainMenuID();

    public static GameDataDTO GetGameData() => _gamePersistance.GetGameData();

    public static void SaveGamedata(GameDataDTO gameDataDTO) => _gamePersistance.SaveGamedata(gameDataDTO);

    public static void RevertDefaultGameData() => _gamePersistance.RevertDefaultGameData();
}