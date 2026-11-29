using UnityEngine;

public class LevelStaticData
{
    public string LevelName {get; private set;}
    public string LoadSceneID {get; private set;}
    public Texture2D Image {get; private set;}
    public string NextSceneID {get; private set;}
    public bool Locked {get; private set;}
    public bool FullComplete {get; private set;}

    public LevelStaticData(
        string levelName,
        string loadSceneID,
        Texture2D image, 
        string nextSceneID,
        bool locked,
        bool fullComplete
    ) {
        LevelName = levelName;
        LoadSceneID = loadSceneID;
        Image = image;
        NextSceneID = nextSceneID;
        Locked = locked;
        FullComplete = fullComplete;
    }

    public void LoadData()
    {
        if(NextSceneID == null)
        {
           LevelStaticDTO levelStaticDTO = JsonManager.LoadLevelStaticData(LoadSceneID);
           NextSceneID = levelStaticDTO.nextSceneID;
           LevelName = levelStaticDTO.levelName;
        }
    }

    public void NewSceneTransition(string loadID)
    {
        LoadSceneID = loadID;
        NextSceneID = null;
    }
}