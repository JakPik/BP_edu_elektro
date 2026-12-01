using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Game Persistance", menuName = "GameData/GamePersistance")]
public class GamePersistanceSO: ScriptableObject
{
    [SerializeField] private string _mainMenu;
    [SerializeField] private string _nextLevelSceneID;
    [SerializeField] private LevelData _curLevel;
   // [SerializeField] private string _continueLevel;
    [SerializeField] private LevelDifficulty _LevelDifficulty;
    [SerializeField] private bool _lowVFXEnabled = false;

    public void LoadingLevel()
    {
        if(_curLevel == null)
        {
            _curLevel = new LevelData(JsonManager.LoadLevelStaticData(SceneManager.GetActiveScene().name).DTO_ToLevelStaticData());
        }
        _curLevel.LoadLevelData();
    }

    public bool IsLowVFXEnabled() => _lowVFXEnabled;

    public void UpdateLevelData(DifficultyData currentLevelData)
    {
        _curLevel.UpdateLevelData(_LevelDifficulty, currentLevelData);
    }

    public LevelImprovements GetLevelImprovements() => _curLevel.LevelDynamicData.GetLevelImprovements();

    public void SetLoadLevel(LevelData level, LevelDifficulty levelDifficulty)
    {
        _LevelDifficulty = levelDifficulty;
        _curLevel = level;
    }

    public void SetLoadLevel()
    {
        _LevelDifficulty = LevelDifficulty.EASY;
      //  _curLevel = _nextLevelSceneID;
    }

    public void SetLevelDifficutly(LevelDifficulty levelDifficulty)
    {
        _LevelDifficulty = levelDifficulty;
    }

    public string GetCurLevelID() => _curLevel.LevelStaticData.LoadSceneID;
    public string GetNextLevelID() => "_nextLevelSceneID?.levelID";
    public LevelDifficulty GetLevelDifficulty() => _LevelDifficulty;

    public void OnLevelCompletion()
    {
        string nextLevelLoadID = _curLevel.LevelStaticData.NextSceneID;

        if(_curLevel.LevelStaticData.LoadSceneID == _nextLevelSceneID && nextLevelLoadID == null)
        {
            _curLevel.NewSceneTransition(_mainMenu);
            return;
        }

        _curLevel.NewSceneTransition(nextLevelLoadID);
        LevelDynamicDTO levelDynamicDTO = JsonManager.LoadLevelPersistenceData(nextLevelLoadID);
        if(levelDynamicDTO.locked)
        {
            LevelStaticDTO levelStaticDTO = JsonManager.LoadLevelStaticData(nextLevelLoadID);
            levelStaticDTO.locked = false;
            JsonManager.SaveLevelStaticData(levelStaticDTO, nextLevelLoadID);
        }
        levelDynamicDTO.locked = false;
        JsonManager.SaveLevelPersistenceData(levelDynamicDTO, nextLevelLoadID);
    }

    public string GetMainMenuID() => _mainMenu;
}