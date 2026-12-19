/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelStaticData
 */

using UnityEngine;

/// <summary>
/// Stores static level information, including its name, scene identifiers,
/// display image, and completion flags.
/// </summary>
public class LevelStaticData
{
    /// <summary>
    /// Name of the level.
    /// </summary>
    public string LevelName {get; private set;}

    /// <summary>
    /// Identifier of the scene associated with this level.
    /// </summary>
    public string LoadSceneID {get; private set;}

    /// <summary>
    /// Image representing the level.
    /// </summary>
    public Texture2D Image {get; private set;}

    /// <summary>
    /// Identifier of the scene to be loaded after this level.
    /// </summary>
    public string NextSceneID {get; private set;}

    /// <summary>
    /// Completion and progression flags associated with this level.
    /// </summary>
    public LevelStateFlagsDTO LevelStateFlags {get; private set;}

    /// <summary>
    /// Initializes the static level information and loads its completion flags.
    /// </summary>
    /// <param name="levelName">Name of the level.</param>
    /// <param name="loadSceneID">Identifier of the scene associated with this level.</param>
    /// <param name="image">Image representing the level.</param>
    /// <param name="nextSceneID">Identifier of the next scene to load.</param>
    public LevelStaticData(
        string levelName,
        string loadSceneID,
        Texture2D image, 
        string nextSceneID
    ) {
        LevelName = levelName;
        LoadSceneID = loadSceneID;
        Image = image;
        NextSceneID = nextSceneID;
        LevelStateFlags = JsonManager.LoadLevelStateFlags(LoadSceneID);
    }

    /// <summary>
    /// Loads missing level information and refreshes its completion flags.
    /// </summary>
    public void LoadData()
    {
        if(NextSceneID == null)
        {
           LevelStaticDTO levelStaticDTO = JsonManager.LoadLevelStaticData(LoadSceneID);
           NextSceneID = levelStaticDTO.nextSceneID;
           LevelName = levelStaticDTO.levelName;
        }
        LevelStateFlags = JsonManager.LoadLevelStateFlags(LoadSceneID);
    }

    /// <summary>
    /// Updates the scene identifier in preparation for a scene transition.
    /// Resets the next scene identifier so it can be loaded again.
    /// </summary>
    /// <param name="loadID">Identifier of the scene to load.</param>
    public void NewSceneTransition(string loadID)
    {
        LoadSceneID = loadID;
        NextSceneID = null;
    }
}