/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelData
 */

using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Manages the static configuration and dynamic progress data of a level.
/// </summary>
public class LevelData
{
    /// <summary>
    /// Static level information, including its name, scene identifiers, image, and completion flags.
    /// </summary>
    public LevelStaticData LevelStaticData {get; private set;}

    /// <summary>
    /// Dynamic level data containing the best evaluation results for each difficulty.
    /// </summary>
    public LevelDynamicData LevelDynamicData {get; set;}

    /// <summary>
    /// Initializes level data with the specified static information.
    /// </summary>
    /// <param name="levelStaticData">Static information defining the level.</param>
    public LevelData(LevelStaticData levelStaticData)
    {
        LevelStaticData = levelStaticData;
    }

    /// <summary>
    /// Loads the static level information and retrieves saved progress and evaluation data if not already loaded.
    /// </summary>
    /// <returns>An enumerator for executing the loading process as a coroutine.</returns>
    public IEnumerator LoadLevelData()
    {
        LevelStaticData.LoadData();

        if(LevelDynamicData == null)
        {
            Task<LevelDynamicDTO> loadTask = Task.Run(() =>
            JsonManager.LoadLevelPersistenceData(LevelStaticData.LoadSceneID));

            yield return new WaitUntil(() => loadTask.IsCompleted);

            if(!loadTask.IsFaulted) LevelDynamicData = loadTask.Result.DTO_ToLevelDynamicData();
        }
    }

    /// <summary>
    /// Updates and saves the level's evaluation data for the specified difficulty.
    /// </summary>
    /// <param name="levelDifficulty">Difficulty whose evaluation data should be updated.</param>
    /// <param name="currentLevelData">New evaluation data for the specified difficulty.</param>
    public void UpdateLevelData(LevelDifficulty levelDifficulty, DifficultyData currentLevelData)
    {
        LevelDynamicData.UpdateLevelData(levelDifficulty, currentLevelData, LevelStaticData.LoadSceneID, LevelStaticData.LevelStateFlags.fullComplete);
    }

    /// <summary>
    /// Updates the scene identifier and resets the dynamic data in preparation for a scene transition.
    /// </summary>
    /// <param name="loadID">Identifier of the scene to be loaded.</param>
    public void NewSceneTransition(string loadID)
    {
        LevelStaticData.NewSceneTransition(loadID);
        LevelDynamicData = null;
    }
}