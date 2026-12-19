/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GamePersistanceSO
 */

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Game Persistance", menuName = "GameData/GamePersistance")]
public class GamePersistanceSO: ScriptableObject
{
    [SerializeField] private string _mainMenu;
    [SerializeField] private LevelData _curLevel;
    [SerializeField] private LevelDifficulty _LevelDifficulty;
    private string _nextLoadID;

    private GameDataDTO _gameData;

    private const string _defaultLevelToLoad = "Level_1";

    public GameDataDTO GetGameData() {
        if(!_gameData.DataLoaded())
        {
            _gameData = JsonManager.LoadGameData();
        }
        return _gameData;
    }

    public void SaveGamedata(GameDataDTO gameDataDTO)
    {
        gameDataDTO.currentLevelID = _gameData.currentLevelID;
        gameDataDTO.latestUnlockedLevelID = _gameData.latestUnlockedLevelID;
        gameDataDTO.continueLevelID = _gameData.continueLevelID;
        JsonManager.SaveGameData(gameDataDTO);
        _gameData = gameDataDTO;
    }

    public void RevertDefaultGameData()
    {
        _gameData.SetDefaultData();
        JsonManager.SaveGameData(_gameData);
    }

    public IEnumerator LoadingLevel()
    {
        if(_curLevel == null)
        {
            _curLevel = new LevelData(JsonManager.LoadLevelStaticData(SceneManager.GetActiveScene().name).DTO_ToLevelStaticData());
        }
        _gameData.continueLevelDifficulty = _LevelDifficulty;
        _gameData.continueLevelID = _curLevel.LevelStaticData.LoadSceneID;
        JsonManager.SaveGameData(_gameData);
        yield return _curLevel.LoadLevelData();
    }

    public VFXLevel GetVFXLevel() => _gameData.vfxLevel;

    public void UpdateLevelData(DifficultyData currentLevelData)
    {
        _curLevel.UpdateLevelData(_LevelDifficulty, currentLevelData);
    }

    public (string levelName, string levelDescription) GetLevelDescriptor()
    {
        string levelName = _curLevel.LevelStaticData.LoadSceneID.Replace("Level_", "Úroveň ");
        string levelDescription = _curLevel.LevelStaticData.LevelName;
        return (levelName, levelDescription);
    }

    public LevelImprovements GetLevelImprovements() => _curLevel.LevelDynamicData.GetLevelImprovements();

    public void SetLevelToLoad(LevelData level, LevelDifficulty levelDifficulty)
    {
        _LevelDifficulty = levelDifficulty;
        _curLevel = level;
        _nextLoadID = level.LevelStaticData.LoadSceneID;
    }

    public void SetLatestUnlockedLevelToLoad()
    {
        _LevelDifficulty = LevelDifficulty.EASY;
        _nextLoadID = _gameData.latestUnlockedLevelID;
    }

    public void SetContinueLevelToLoad()
    {
        _LevelDifficulty = _gameData.continueLevelDifficulty;
        _nextLoadID = _gameData.continueLevelID;
    }

    public string GetLevelIDToLoad() => _nextLoadID != "" ? _nextLoadID : _defaultLevelToLoad/*_curLevel.LevelStaticData.LoadSceneID*/;
    public string GetContninueLevelID() => _gameData.continueLevelID;
    public LevelDifficulty GetLevelDifficulty() => _LevelDifficulty;

    public void OnLevelCompletion()
    {
        _gameData.continueLevelID = "";
        string nextLevelLoadID = _curLevel.LevelStaticData.NextSceneID;

        if(_curLevel.LevelStaticData.LoadSceneID == _gameData.latestUnlockedLevelID && nextLevelLoadID == null)
        {
            _nextLoadID = _mainMenu;
            return;
        }

        _nextLoadID = nextLevelLoadID;
        _curLevel.NewSceneTransition(nextLevelLoadID);
        //LevelDynamicDTO levelDynamicDTO = JsonManager.LoadLevelPersistenceData(nextLevelLoadID);
        LevelStateFlagsDTO levelStateFlags = JsonManager.LoadLevelStateFlags(nextLevelLoadID);
        if(levelStateFlags.locked)
        {
            //LevelStaticDTO levelStaticDTO = JsonManager.LoadLevelStaticData(nextLevelLoadID);
            _gameData.latestUnlockedLevelID = nextLevelLoadID;
            levelStateFlags.locked = false;
            JsonManager.SaveLevelStateFlags(levelStateFlags, nextLevelLoadID);
        }
        JsonManager.SaveGameData(_gameData);
        //levelDynamicDTO.locked = false;
        //JsonManager.SaveLevelPersistenceData(levelDynamicDTO, nextLevelLoadID);
    }

    public string GetMainMenuID() => _mainMenu;
}