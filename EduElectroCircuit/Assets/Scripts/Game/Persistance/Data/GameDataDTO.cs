/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GameDataDTO
 */

[System.Serializable]
public struct GameDataDTO
{
    private bool _dataLoaded;
    public string currentLevelID;
    public string latestUnlockedLevelID;
    public string continueLevelID;
    public LevelDifficulty continueLevelDifficulty;

    public VFXLevel vfxLevel;
    public int resolutionWidth;
    public int resolutionHeight;
    public bool fullScreenMode;

    public float masterVolume;
    public float musicVolume;
    public float sfxVolume;

    public float cameraSensitivity;

    public bool defaultValues;

    public bool DataLoaded() => _dataLoaded;
    public bool SetDataLoaded() => _dataLoaded = true;

    public void LoadNewObject()
    {
        _dataLoaded = true;
        currentLevelID = "Level_1";
        latestUnlockedLevelID = "Level_1";
        continueLevelID = "";
        
        SetDefaultData();
    }

    public void SetDefaultData()
    {
        defaultValues = true;

        vfxLevel = VFXLevel.HIGH_VFX;
        resolutionWidth = 1920;
        resolutionHeight = 1080;
        fullScreenMode = true;

        masterVolume = 1;
        musicVolume = 1;
        sfxVolume = 1;

        cameraSensitivity = 0.1f;
    }
}