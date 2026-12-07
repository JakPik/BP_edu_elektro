[System.Serializable]
public class LevelStaticDTO
{
    public string levelName;
    public string loadSceneID;
    public string nextSceneID;
    public string imagePath;

    public LevelStaticData DTO_ToLevelStaticData()
    {
        return new LevelStaticData(
            levelName,
            loadSceneID,
            TextureResourceManager.LoadTextureResource(imagePath),
            nextSceneID
        );
    }
}