using UnityEngine;

public class LevelStaticData
{
    public string LevelName {get; private set;}
    public string LoadSceneID {get; private set;}
    public Texture2D Image {get; private set;}
    public string NextSceneID {get; private set;}
    public LevelStateFlagsDTO LevelStateFlags {get; private set;}

    public LevelStaticData(
        string levelName,
        string loadSceneID,
        Texture2D image, 
        string nextSceneID
    ) {
        LevelName = levelName;
        LoadSceneID = loadSceneID;
        Image = image;
        NextSceneID = nextSceneID;
        LevelStateFlags = JsonManager.LoadLevelStateFlags(LoadSceneID);
    }

    public void LoadData()
    {
        if(NextSceneID == null)
        {
           LevelStaticDTO levelStaticDTO = JsonManager.LoadLevelStaticData(LoadSceneID);
           NextSceneID = levelStaticDTO.nextSceneID;
           LevelName = levelStaticDTO.levelName;
        }
        LevelStateFlags = JsonManager.LoadLevelStateFlags(LoadSceneID);
    }

    public void NewSceneTransition(string loadID)
    {
        LoadSceneID = loadID;
        NextSceneID = null;
    }
}