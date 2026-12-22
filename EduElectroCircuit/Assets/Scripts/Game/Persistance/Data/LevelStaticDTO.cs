/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelStaticDTO
 */

/// <summary>
/// Stores static level information in a serializable format for saving and loading level data.
/// </summary>
[System.Serializable]
public class LevelStaticDTO
{
    /// <summary>
    /// Name of the level.
    /// </summary>
    public string levelName;

    /// <summary>
    /// Identifier of the scene containing the level.
    /// </summary>
    public string loadSceneID;

    /// <summary>
    /// Identifier of the next scene to load after completing the level.
    /// </summary>
    public string nextSceneID;

    /// <summary>
    /// Resource path of the level image.
    /// </summary>
    public string imagePath;

    /// <summary>
    /// Converts the serialized level data into a <see cref="LevelStaticData"/> object.
    /// </summary>
    /// <returns>Level static data reconstructed from this DTO.</returns>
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