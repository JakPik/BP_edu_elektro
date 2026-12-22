/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: JsonManager
 */

using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Provides methods for loading and saving game, level, and room data
/// using JSON serialization and Unity resources.
/// </summary>
public static class JsonManager
{
    /// <summary>
    /// Loads room data for the specified level and difficulty.
    /// </summary>
    /// <param name="level">Identifier of the level containing the room data.</param>
    /// <param name="load_saveID">Optional identifier of the room data to load. If <see langword="null"/> or out of range, a random entry is selected.</param>
    /// <param name="levelDifficulty">Difficulty of the level.</param>
    /// <returns>The loaded room data, or <see langword="null"/> if no room data is found.</returns>
    public static RoomDTO LoadRoomDTOJson(string level, int? load_saveID, LevelDifficulty levelDifficulty)
    {
        string resourcePath = 
        "Data/" +
        level +
        "/" +
        levelDifficulty.ToString();

        TextAsset[] files = LoadFiles<TextAsset>(resourcePath);
        if(files == null) return null;

        if(load_saveID != null && load_saveID < files.Length) {
            return JsonUtility.FromJson<RoomDTO>(files[load_saveID.Value].text);
        }
        else
        {
            return JsonUtility.FromJson<RoomDTO>(files[Random.Range(0, files.Length)].text);
        }
    }

    /// <summary>
    /// Loads static data for all available levels.
    /// </summary>
    /// <returns>A list of loaded level data, or <see langword="null"/> if no data is found.</returns>
    public static List<LevelStaticDTO> LoadLevelsStaticData()
    {
        TextAsset[] files = LoadFiles<TextAsset>("Data/SaveFile/LevelStaticData");
        if(files == null) return null;

        List<LevelStaticDTO> levelStaticDTOs = new List<LevelStaticDTO>();
        foreach(TextAsset json in files)
        {
            levelStaticDTOs.Add(JsonUtility.FromJson<LevelStaticDTO>(json.text));
        }
        return levelStaticDTOs;
    }

    /// <summary>
    /// Loads static data for the specified level.
    /// </summary>
    /// <param name="dataID">Identifier of the level whose data should be loaded.</param>
    /// <returns>The loaded level data, or <see langword="null"/> if the data is not found.</returns>
    public static LevelStaticDTO LoadLevelStaticData(string dataID)
    {
        TextAsset file = LoadFile<TextAsset>("Data/SaveFile/LevelStaticData/" + dataID);
        if(file == null) return null;

        return JsonUtility.FromJson<LevelStaticDTO>(file.text);
    }

    /// <summary>
    /// Loads the saved state flags for the specified level.
    /// </summary>
    /// <param name="dataID">Identifier of the level whose state flags should be loaded.</param>
    /// <returns>The loaded level state flags, or default flags if no valid saved data is found.</returns>
    public static LevelStateFlagsDTO LoadLevelStateFlags(string dataID)
    {
        string filePath = Path.Combine(
        Application.persistentDataPath,
        "LevelPersistenceData",
        "StateFlags",
        dataID +".json"
        );
        if (!File.Exists(filePath))
            return new LevelStateFlagsDTO();

        string json = File.ReadAllText(filePath);

        LevelStateFlagsDTO levelDynamicDTO = JsonUtility.FromJson<LevelStateFlagsDTO>(json);

        return levelDynamicDTO != null ? levelDynamicDTO : new LevelStateFlagsDTO();
    }

    /// <summary>
    /// Loads the saved evaluation data for the specified level.
    /// </summary>
    /// <param name="dataID">Identifier of the level whose evaluation data should be loaded.</param>
    /// <returns>The loaded level evaluation data, or default data if no valid saved data is found.</returns>
    public static LevelDynamicDTO LoadLevelPersistenceData(string dataID)
    {
        string filePath = Path.Combine(
        Application.persistentDataPath,
        "LevelPersistenceData",
        dataID +".json"
        );
        if (!File.Exists(filePath))
            return new LevelDynamicDTO();

        string json = File.ReadAllText(filePath);

        LevelDynamicDTO levelDynamicDTO = JsonUtility.FromJson<LevelDynamicDTO>(json);

        return levelDynamicDTO != null ? levelDynamicDTO : new LevelDynamicDTO();
    }

    /// <summary>
    /// Loads the saved game data or initializes a new game data object if no save file exists.
    /// </summary>
    /// <returns>The loaded or newly initialized game data.</returns>
    public static GameDataDTO LoadGameData()
    {
        string filePath = Path.Combine(
        Application.persistentDataPath,
        "GamePersistance",
        "GameSaveData.json"
        );
        GameDataDTO gameDataDTO;
        if (!File.Exists(filePath))
        {
            gameDataDTO = new GameDataDTO();
            gameDataDTO.LoadNewObject();
            return gameDataDTO;
        }
            

        string json = File.ReadAllText(filePath);

        gameDataDTO = JsonUtility.FromJson<GameDataDTO>(json);
        gameDataDTO.SetDataLoaded();

        return gameDataDTO;
    }

    private static T[] LoadFiles<T>(string resourcePath)
    where T: Object
    {
        T[] files = Resources.LoadAll<T>(resourcePath);

        if (files == null || files.Length == 0)
        {
            Logger.Log(
                "JsonManager",
                "LoadFiles",
                "No JSON files found at Resources/" + resourcePath,
                LogType.WARNING
            );

            return null;
        }

        return files;
    }

    private static T LoadFile<T>(string resourcePath)
    where T: Object
    {
        T files = Resources.Load<T>(resourcePath);

        if (files == null)
        {
            Logger.Log(
                "JsonManager",
                "LoadFiles",
                "No JSON files found at Resources/" + resourcePath,
                LogType.WARNING
            );

            return null;
        }

        return files;
    }

    /// <summary>
    /// Saves room data for the specified level and difficulty.
    /// </summary>
    /// <param name="level">Identifier of the level containing the room data.</param>
    /// <param name="roomData">Room data to serialize and save.</param>
    /// <param name="load_saveID">Identifier used to save the room data. If <c>-1</c>, a new identifier is generated based on the number of existing resources.</param>
    /// <param name="levelDifficulty">Difficulty associated with the room data.</param>
    public static void SaveRoomDTOJson(string level,RoomDTO roomData, int load_saveID, LevelDifficulty levelDifficulty)
    {
        string json = JsonUtility.ToJson(roomData, true);

        string resourcePath = 
            "Data/" +
            level +
            "/" +
            levelDifficulty.ToString() +
            "/";

        int saveID = load_saveID == -1? GetNumberOfResources<TextAsset>(resourcePath) : load_saveID;

        SaveJson(resourcePath, json, "RoomData_" + saveID, "Room Set up with id: " + saveID + ", successfully saved");
    }

    /// <summary>
    /// Saves the specified level evaluation data to persistent storage.
    /// </summary>
    /// <param name="levelDetail">Level evaluation data to serialize and save.</param>
    /// <param name="dataID">Identifier of the level associated with the data.</param>
    public static void SaveLevelPersistenceData(LevelDynamicDTO levelDetail, string dataID)
    {
        string directory = Path.Combine(
            Application.persistentDataPath,
            "LevelPersistenceData"
        );

        Directory.CreateDirectory(directory);

        string filePath = Path.Combine(directory, dataID + ".json");

        string json = JsonUtility.ToJson(levelDetail, true);

        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// Saves the specified game data to persistent storage.
    /// </summary>
    /// <param name="gameData">Game data to serialize and save.</param>
    public static void SaveGameData(GameDataDTO gameData)
    {
        string directory = Path.Combine(
            Application.persistentDataPath,
            "GamePersistance"
        );

        Directory.CreateDirectory(directory);

        string filePath = Path.Combine(directory, "GameSaveData.json");

        string json = JsonUtility.ToJson(gameData, true);

        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// Saves the specified level state flags to persistent storage.
    /// </summary>
    /// <param name="levelStateFlags">Level state flags to serialize and save.</param>
    /// <param name="dataID">Identifier of the level associated with the state flags.</param>
    public static void SaveLevelStateFlags(LevelStateFlagsDTO levelStateFlags, string dataID)
    {
        string directory = Path.Combine(
            Application.persistentDataPath,
            "LevelPersistenceData",
            "StateFlags"
        );

        Directory.CreateDirectory(directory);

        string filePath = Path.Combine(directory, dataID + ".json");

        string json = JsonUtility.ToJson(levelStateFlags, true);

        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// Checks whether the directory containing saved level state flags exists.
    /// </summary>
    /// <returns><see langword="true"/> if the directory exists; otherwise, <see langword="false"/>.</returns>
    public static bool GetDirectoryStateFlagsExists()
    {
        string directory = Path.Combine(
            Application.persistentDataPath,
            "LevelPersistenceData",
            "StateFlags"
        );
        return Directory.Exists(directory);
    }

    private static void SaveJson(string resourcePath, string json, string fileName, string logMessage)
    {
        string directory = GetDirectory(resourcePath);

        Directory.CreateDirectory(directory);

        File.WriteAllText(directory + fileName + ".json", json);
        Logger.Log("JsonManager", "SaveJson", logMessage, LogType.SUCCESS);
    }

    private static string GetDirectory(string resourcePath)
    {
        return Path.Combine(
            Application.dataPath,
            "Resources",
            resourcePath
        );
    }

    private static int GetNumberOfResources<T>(string resourcePath)
    where T: Object
    {
        return Resources.LoadAll<T>(resourcePath).Length;
    }
}