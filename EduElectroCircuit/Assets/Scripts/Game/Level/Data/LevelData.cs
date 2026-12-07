using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class LevelData
{
    public LevelStaticData LevelStaticData {get; private set;}
    public LevelDynamicData LevelDynamicData {get; set;}

    public LevelData(LevelStaticData levelStaticData)
    {
        LevelStaticData = levelStaticData;
    }

    public IEnumerator LoadLevelData()
    {
        LevelStaticData.LoadData();

        if(LevelDynamicData == null)
        {
            Task<LevelDynamicDTO> loadTask = Task.Run(() =>
            JsonManager.LoadLevelPersistenceData(LevelStaticData.LoadSceneID));

            yield return new WaitUntil(() => loadTask.IsCompleted);

            if(!loadTask.IsFaulted) LevelDynamicData = loadTask.Result.DTO_ToLevelDynamicData();
        }
    }

    public void UpdateLevelData(LevelDifficulty levelDifficulty, DifficultyData currentLevelData)
    {
        LevelDynamicData.UpdateLevelData(levelDifficulty, currentLevelData, LevelStaticData.LoadSceneID, LevelStaticData.LevelStateFlags.fullComplete);
    }

    public void NewSceneTransition(string loadID)
    {
        LevelStaticData.NewSceneTransition(loadID);
        LevelDynamicData = null;
    }
}