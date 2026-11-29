[System.Serializable]
public class LevelStaticDTO
{
    public string levelName;
    public string loadSceneID;
    public string nextSceneID;
    public string imagePath;
    public bool locked;
    public bool fullComplete;

    public LevelStaticData DTO_ToLevelStaticData()
    {
        return new LevelStaticData(
            levelName,
            loadSceneID,
            TextureResourceManager.LoadTextureResource(imagePath),
            nextSceneID,
            locked,
            fullComplete
        );
    }
}