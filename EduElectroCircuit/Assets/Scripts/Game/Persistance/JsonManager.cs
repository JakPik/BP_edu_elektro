using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;

public static class JsonManager
{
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

    public static LevelStaticDTO LoadLevelStaticData(string dataID)
    {
        TextAsset file = LoadFile<TextAsset>("Data/SaveFile/LevelStaticData/" + dataID);
        if(file == null) return null;

        return JsonUtility.FromJson<LevelStaticDTO>(file.text);
    }

    public static List<LevelDynamicDTO> LoadLevelsPersistenceData()
    {
        TextAsset[] files = LoadFiles<TextAsset>("Data/SaveFile/LevelPersistenceData");
        if(files == null) return null;

        List<LevelDynamicDTO> levelDynamicDTOs = new List<LevelDynamicDTO>();
        foreach(TextAsset json in files)
        {
            levelDynamicDTOs.Add(JsonUtility.FromJson<LevelDynamicDTO>(json.text));
        }
        return levelDynamicDTOs;
    }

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

        return JsonUtility.FromJson<LevelDynamicDTO>(json);


       /* TextAsset file = LoadFile<TextAsset>("Data/SaveFile/LevelPersistenceData/" + dataID);
        if(file == null) return null;

        return JsonUtility.FromJson<LevelDynamicDTO>(file.text);*/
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

       /*string json = JsonUtility.ToJson(levelDetail, true);
        SaveJson("Data/SaveFile/LevelPersistenceData/", json, dataID, "Level detail for " + dataID + ", successfully saved");*/
    }

    public static void SaveLevelStaticData(LevelStaticDTO levelDetail, string dataID)
    {
        string json = JsonUtility.ToJson(levelDetail, true);
        SaveJson("Data/SaveFile/LevelStaticData/", json, dataID, "Level detail for " + dataID + ", successfully saved");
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