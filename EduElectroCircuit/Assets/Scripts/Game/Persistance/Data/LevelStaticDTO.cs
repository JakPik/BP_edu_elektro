/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelStaticDTO
 */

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