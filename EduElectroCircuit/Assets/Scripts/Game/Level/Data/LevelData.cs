public class LevelData
{
    public LevelStaticData LevelStaticData {get; private set;}
    public LevelDynamicData LevelDynamicData {get; set;}

    public LevelData(LevelStaticData levelStaticData)
    {
        LevelStaticData = levelStaticData;
    }

    public void LoadLevelData()
    {
        LevelStaticData.LoadData();
        if(LevelDynamicData == null)
        {
            LevelDynamicDTO levelDynamicDTO = JsonManager.LoadLevelPersistenceData(LevelStaticData.LoadSceneID);
            LevelDynamicData = levelDynamicDTO.DTO_ToLevelDynamicData();
        }
    }

    public void UpdateLevelData(LevelDifficulty levelDifficulty, DifficultyData currentLevelData)
    {
        LevelDynamicData.UpdateLevelData(levelDifficulty, currentLevelData, LevelStaticData.LoadSceneID);
    }

    public void NewSceneTransition(string loadID)
    {
        LevelStaticData.NewSceneTransition(loadID);
        LevelDynamicData = null;
    }
}