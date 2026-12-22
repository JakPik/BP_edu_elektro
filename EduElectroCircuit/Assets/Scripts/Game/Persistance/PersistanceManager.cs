/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: PersistanceManager
 */

using System.Collections;
using UnityEngine;

/// <summary>
/// Provides static access to game persistence functionality, including game data,
/// level progression, loading, and saving.
/// </summary>
public static class PersistanceManager
{
    private static GamePersistanceSO _gamePersistance;

    /// <summary>
    /// Initializes the persistence manager by loading the game persistence ScriptableObject.
    /// </summary>
    public static void InitPersistance()
    {
        if(_gamePersistance != null) return;
        _gamePersistance = Resources.Load<GamePersistanceSO>("ScriptableObjects/Game/GamePersistance");
    }

    /// <summary>
    /// Loads the current level and its associated data.
    /// </summary>
    /// <returns>An enumerator for executing the level loading process as a coroutine.</returns>
    public static IEnumerator LoadingLevel()
    {
        yield return _gamePersistance.LoadingLevel();
    }

    /// <summary>
    /// Gets the currently selected visual effects quality level.
    /// </summary>
    /// <returns>The selected <see cref="VFXLevel"/>.</returns>
    public static VFXLevel GetVFXLevel() => _gamePersistance.GetVFXLevel();

    /// <summary>
    /// Updates the evaluation data of the current level for the selected difficulty.
    /// </summary>
    /// <param name="currentLevelData">New evaluation data for the current difficulty.</param>
    public static void UpdateLevelData(DifficultyData currentLevelData)
    {
        _gamePersistance.UpdateLevelData(currentLevelData);
    }

    /// <summary>
    /// Gets the improvements achieved in the current level's evaluation results.
    /// </summary>
    /// <returns>Improvement indicators for the current level.</returns>
    public static LevelImprovements GetLevelImprovements() => _gamePersistance.GetLevelImprovements();

    /// <summary>
    /// Sets the specified level and difficulty as the next ones to load.
    /// </summary>
    /// <param name="levelData">Level to load.</param>
    /// <param name="levelDifficulty">Difficulty to use for the selected level.</param>
    public static void SetLevelToLoad(LevelData levelData, LevelDifficulty levelDifficulty)
    {
        _gamePersistance.SetLevelToLoad(levelData, levelDifficulty);
    }

    /// <summary>
    /// Sets the next level to load based on the selected progression option.
    /// </summary>
    /// <param name="continueLevel">
    /// Determines whether to load the continue level.
    /// If <see langword="false"/>, the latest unlocked level is selected.
    /// Defaults to <see langword="false"/>.
    /// </param>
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

    /// <summary>
    /// Gets the identifier of the next level to load.
    /// </summary>
    /// <returns>The next level identifier.</returns>
    public static string GetLevelIDToLoad() => _gamePersistance.GetLevelIDToLoad();

    /// <summary>
    /// Gets the display name and description of the current level.
    /// </summary>
    /// <returns>A tuple containing the level name and description, respectively.</returns>
    public static (string levelName, string levelDescription) GetLevelDescriptor() => _gamePersistance.GetLevelDescriptor();

    /// <summary>
    /// Gets the difficulty selected for the next level to load.
    /// </summary>
    /// <returns>The selected <see cref="LevelDifficulty"/>.</returns>
    public static LevelDifficulty GetLevelDifficulty() => _gamePersistance.GetLevelDifficulty();

    /// <summary>
    /// Gets the identifier of the level selected for continuing the game.
    /// </summary>
    /// <returns>The continue level identifier.</returns>
    public static string GetContninueLevelID() => _gamePersistance.GetContninueLevelID();

    /// <summary>
    /// Gets the identifier of the latest unlocked level.
    /// </summary>
    /// <returns>The latest unlocked level identifier.</returns>
    public static string GetLatestLevelID() => _gamePersistance.GetLatestLevelID();

    /// <summary>
    /// Handles level completion and determines the next level to load.
    /// </summary>
    public static void OnLevelCompletion() => _gamePersistance.OnLevelCompletion();

    /// <summary>
    /// Gets the identifier of the main menu scene.
    /// </summary>
    /// <returns>The main menu scene identifier.</returns>
    public static string GetMainMenuID() => _gamePersistance.GetMainMenuID();

    /// <summary>
    /// Gets the current game data.
    /// </summary>
    /// <returns>The loaded game data.</returns>
    public static GameDataDTO GetGameData() => _gamePersistance.GetGameData();

    /// <summary>
    /// Saves the specified game data.
    /// </summary>
    /// <param name="gameDataDTO">Game data to save.</param>
    public static void SaveGamedata(GameDataDTO gameDataDTO) => _gamePersistance.SaveGamedata(gameDataDTO);

    /// <summary>
    /// Resets the game settings to their default values and saves them.
    /// </summary>
    public static void RevertDefaultGameData() => _gamePersistance.RevertDefaultGameData();
}