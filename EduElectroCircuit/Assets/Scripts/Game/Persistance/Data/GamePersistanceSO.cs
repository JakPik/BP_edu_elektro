using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Game Persistance", menuName = "GameData/GamePersistance")]
public class GamePersistanceSO: ScriptableObject
{
    [SerializeField] private string _mainMenu;
    [SerializeField] private string _latestUnlockedLevelID;
    [SerializeField] private LevelData _curLevel;
    [SerializeField] private LevelDifficulty _LevelDifficulty;
    [SerializeField] private bool _lowVFXEnabled = false;
    private string _nextLoadID;
    private string _continueLevel;

    private GameDataDTO gameData;

    private const string _defaultLevelToLoad = "Level_1";

    public GameDataDTO GetGameData() {
        if(!gameData.DataLoaded())
        {
            gameData = JsonManager.LoadGameData();
        }
        return gameData;
    }

    public void SaveGamedata(GameDataDTO gameDataDTO)
    {
        gameDataDTO.currentLevelID = gameData.currentLevelID;
        gameDataDTO.latestUnlockedLevelID = gameData.latestUnlockedLevelID;
        gameDataDTO.continueLevelID = gameData.continueLevelID;
        JsonManager.SaveGameData(gameDataDTO);
        gameData = gameDataDTO;
    }

    public void RevertDefaultGameData()
    {
        gameData.SetDefaultData();
        JsonManager.SaveGameData(gameData);
    }

    public IEnumerator LoadingLevel()
    {
        if(_curLevel == null)
        {
            _curLevel = new LevelData(JsonManager.LoadLevelStaticData(SceneManager.GetActiveScene().name).DTO_ToLevelStaticData());
        }
        yield return _curLevel.LoadLevelData();
    }

    public VFXLevel GetVFXLevel() => gameData.vfxLevel;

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
        _nextLoadID = _latestUnlockedLevelID;
    }

    public string GetLevelIDToLoad() => _nextLoadID != "" ? _nextLoadID : _defaultLevelToLoad/*_curLevel.LevelStaticData.LoadSceneID*/;
    public string GetNextLevelID() => "_nextLevelSceneID?.levelID";
    public LevelDifficulty GetLevelDifficulty() => _LevelDifficulty;

    public void OnLevelCompletion()
    {
        string nextLevelLoadID = _curLevel.LevelStaticData.NextSceneID;

        if(_curLevel.LevelStaticData.LoadSceneID == _latestUnlockedLevelID && nextLevelLoadID == null)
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
            _latestUnlockedLevelID = nextLevelLoadID;
            levelStateFlags.locked = false;
            JsonManager.SaveLevelStateFlags(levelStateFlags, nextLevelLoadID);
        }
        //levelDynamicDTO.locked = false;
        //JsonManager.SaveLevelPersistenceData(levelDynamicDTO, nextLevelLoadID);
    }

    public string GetMainMenuID() => _mainMenu;
}