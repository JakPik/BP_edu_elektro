/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GamePersistanceSO
 */

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages persistent game data, level selection, level progression, and saving and loading game progress.
/// </summary>
[CreateAssetMenu(fileName = "Game Persistance", menuName = "GameData/GamePersistance")]
public class GamePersistanceSO: ScriptableObject
{
    [SerializeField] private string _mainMenu;
    [SerializeField] private LevelData _curLevel;
    [SerializeField] private LevelDifficulty _LevelDifficulty;
    private string _nextLoadID;

    private GameDataDTO _gameData;

    private const string _defaultLevelToLoad = "Level_1";

    /// <summary>
    /// Gets the current game data, loading it from storage if it has not been loaded yet.
    /// </summary>
    /// <returns>The loaded game data.</returns>
    public GameDataDTO GetGameData() {
        if(!_gameData.DataLoaded())
        {
            _gameData = JsonManager.LoadGameData();
        }
        return _gameData;
    }

    /// <summary>
    /// Saves the specified game data while preserving the current level progression identifiers.
    /// </summary>
    /// <param name="gameDataDTO">Game data to save.</param>
    public void SaveGamedata(GameDataDTO gameDataDTO)
    {
        gameDataDTO.currentLevelID = _gameData.currentLevelID;
        gameDataDTO.latestUnlockedLevelID = _gameData.latestUnlockedLevelID;
        gameDataDTO.continueLevelID = _gameData.continueLevelID;
        JsonManager.SaveGameData(gameDataDTO);
        _gameData = gameDataDTO;
    }

    /// <summary>
    /// Resets the game settings to their default values and saves them.
    /// </summary>
    public void RevertDefaultGameData()
    {
        _gameData.SetDefaultData();
        JsonManager.SaveGameData(_gameData);
    }

    /// <summary>
    /// Saves the current level as the continue level and loads its data.
    /// </summary>
    /// <returns>An enumerator for executing the level loading process as a coroutine.</returns>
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

    /// <summary>
    /// Gets the currently selected visual effects quality level.
    /// </summary>
    /// <returns>The selected <see cref="VFXLevel"/>.</returns>
    public VFXLevel GetVFXLevel() => _gameData.vfxLevel;

    /// <summary>
    /// Updates the evaluation data of the current level for the selected difficulty.
    /// </summary>
    /// <param name="currentLevelData">New evaluation data for the current difficulty.</param>
    public void UpdateLevelData(DifficultyData currentLevelData)
    {
        _curLevel.UpdateLevelData(_LevelDifficulty, currentLevelData);
    }

    /// <summary>
    /// Gets the display name and description of the current level.
    /// </summary>
    /// <returns>A tuple containing the level name and description, respectively.</returns>
    public (string levelName, string levelDescription) GetLevelDescriptor()
    {
        string levelName = _curLevel.LevelStaticData.LoadSceneID.Replace("Level_", "Úroveň ");
        string levelDescription = _curLevel.LevelStaticData.LevelName;
        return (levelName, levelDescription);
    }

    /// <summary>
    /// Gets the improvements achieved in the current level's evaluation results.
    /// </summary>
    /// <returns>Improvement indicators for the current level.</returns>
    public LevelImprovements GetLevelImprovements() => _curLevel.LevelDynamicData.GetLevelImprovements();

    /// <summary>
    /// Sets the specified level and difficulty as the next ones to load.
    /// </summary>
    /// <param name="level">Level to load.</param>
    /// <param name="levelDifficulty">Difficulty to use for the selected level.</param>
    public void SetLevelToLoad(LevelData level, LevelDifficulty levelDifficulty)
    {
        _LevelDifficulty = levelDifficulty;
        _curLevel = level;
        _nextLoadID = level.LevelStaticData.LoadSceneID;
    }

    /// <summary>
    /// Sets the latest unlocked level as the next level to load using the easy difficulty.
    /// </summary>
    public void SetLatestUnlockedLevelToLoad()
    {
        _LevelDifficulty = LevelDifficulty.EASY;
        _nextLoadID = _gameData.latestUnlockedLevelID;
    }

    /// <summary>
    /// Sets the previously selected continue level and difficulty as the next ones to load.
    /// </summary>
    public void SetContinueLevelToLoad()
    {
        _LevelDifficulty = _gameData.continueLevelDifficulty;
        _nextLoadID = _gameData.continueLevelID;
    }

    /// <summary>
    /// Gets the identifier of the next level to load.
    /// </summary>
    /// <returns>The next level identifier, or the default level identifier if none is set.</returns>
    public string GetLevelIDToLoad() => _nextLoadID != "" ? _nextLoadID : _defaultLevelToLoad/*_curLevel.LevelStaticData.LoadSceneID*/;
    
    /// <summary>
    /// Gets the identifier of the level selected for continuing the game.
    /// </summary>
    /// <returns>The continue level identifier.</returns>
    public string GetContninueLevelID() => _gameData.continueLevelID;

    /// <summary>
    /// Gets the identifier of the latest unlocked level.
    /// </summary>
    /// <returns>The latest unlocked level identifier.</returns>
    public string GetLatestLevelID() => _gameData.latestUnlockedLevelID;

    /// <summary>
    /// Gets the difficulty selected for the next level to load.
    /// </summary>
    /// <returns>The selected <see cref="LevelDifficulty"/>.</returns>
    public LevelDifficulty GetLevelDifficulty() => _LevelDifficulty;

    /// <summary>
    /// Handles level completion, updates progression data, and determines the next level to load.
    /// </summary>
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
        LevelStateFlagsDTO levelStateFlags = JsonManager.LoadLevelStateFlags(nextLevelLoadID);
        if(levelStateFlags.locked)
        {
            _gameData.latestUnlockedLevelID = nextLevelLoadID;
            levelStateFlags.locked = false;
            JsonManager.SaveLevelStateFlags(levelStateFlags, nextLevelLoadID);
        }
        JsonManager.SaveGameData(_gameData);
    }

    /// <summary>
    /// Gets the identifier of the main menu scene.
    /// </summary>
    /// <returns>The main menu scene identifier.</returns>
    public string GetMainMenuID() => _mainMenu;
}