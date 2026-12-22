/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GameDataDTO
 */

/// <summary>
/// Stores game progress and settings in a serializable format for saving and loading game data.
/// </summary>
[System.Serializable]
public struct GameDataDTO
{
    private bool _dataLoaded;

    /// <summary>
    /// Identifier of the currently selected level.
    /// </summary>
    public string currentLevelID;

    /// <summary>
    /// Identifier of the latest unlocked level.
    /// </summary>
    public string latestUnlockedLevelID;

    /// <summary>
    /// Identifier of the level selected for continuing the game.
    /// </summary>
    public string continueLevelID;

    /// <summary>
    /// Difficulty selected for continuing the game.
    /// </summary>
    public LevelDifficulty continueLevelDifficulty;

    /// <summary>
    /// Selected visual effects quality level.
    /// </summary>
    public VFXLevel vfxLevel;

    /// <summary>
    /// Screen resolution width in pixels.
    /// </summary>
    public int resolutionWidth;

    /// <summary>
    /// Screen resolution height in pixels.
    /// </summary>
    public int resolutionHeight;

    /// <summary>
    /// Indicates whether fullscreen mode is enabled.
    /// </summary>
    public bool fullScreenMode;

    /// <summary>
    /// Master audio volume level.
    /// </summary>
    public float masterVolume;

    /// <summary>
    /// Music volume level.
    /// </summary>
    public float musicVolume;

    /// <summary>
    /// Sound effects volume level.
    /// </summary>
    public float sfxVolume;

    /// <summary>
    /// Camera sensitivity setting.
    /// </summary>
    public float cameraSensitivity;

    /// <summary>
    /// Indicates whether the default game settings are being used.
    /// </summary>
    public bool defaultValues;

    /// <summary>
    /// Indicates whether the game data has been loaded.
    /// </summary>
    /// <returns><see langword="true"/> if the game data has been loaded; otherwise, <see langword="false"/>.</returns>
    public bool DataLoaded() => _dataLoaded;

    /// <summary>
    /// Marks the game data as loaded.
    /// </summary>
    public void SetDataLoaded() => _dataLoaded = true;

    /// <summary>
    /// Initializes a new game data object with default progress and settings.
    /// </summary>
    public void LoadNewObject()
    {
        _dataLoaded = true;
        currentLevelID = "Level_1";
        latestUnlockedLevelID = "Level_1";
        continueLevelID = "";
        
        SetDefaultData();
    }

    /// <summary>
    /// Resets the game settings to their default values.
    /// </summary>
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