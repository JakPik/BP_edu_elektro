/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelProgression
 */

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Tracks the player's progression through a level, including room progress,
/// respawns, activations, spawn points, and completion time.
/// </summary>
public class LevelProgression
{
    /// <summary>
    /// Current spawn point used when respawning the player.
    /// </summary>
    public GameObject CurspawnPoint { get; private set; } = null;

    

    /// <summary>
    /// Number of respawns in the current room.
    /// </summary>
    public int numOfRoomRespawns = 0;
    
    /// <summary>
    /// Number of circuit activations in the current room.
    /// </summary>
    public int numOfRoomActivations = 0;

    /// <summary>
    /// Identifier of the room currently being played.
    /// </summary>
    public int CurrentRoomID { get; private set; } = 0;
    
    /// <summary>
    /// Highest room identifier reached during the level.
    /// </summary>
    public int HighestRoomID { get; private set;} = 0;

    private int numOfRespawns = 0;
    private int numOfActivations = 0;

    private long startTime = 0;
    private long endTime = 0;

    /// <summary>
    /// Resets the level progression data and assigns the initial spawn point.
    /// </summary>
    /// <param name="startSpawnPoint">Spawn point used at the beginning of the level.</param>
    public void ResetLevelProgression(GameObject startSpawnPoint)
    {
        CurrentRoomID = 0;
        HighestRoomID = 0;
        numOfRespawns = 0;
        numOfActivations = 0;
        numOfRoomRespawns = 0;
        numOfRoomActivations = 0;
        startTime = 0;

        CurspawnPoint = startSpawnPoint;
    }

    /// <summary>
    /// Updates the current room and spawn point, and records the highest room reached.
    /// </summary>
    /// <param name="spawnPoint">Spawn point associated with the current room.</param>
    /// <param name="roomID">Identifier of the current room.</param>
    public void UpdateLevelProgression(GameObject spawnPoint, int roomID)
    {
        CurrentRoomID = roomID;
        CurspawnPoint = spawnPoint;
        HighestRoomID = roomID > HighestRoomID? roomID: HighestRoomID;
    }

    /// <summary>
    /// Adds the current room's respawn and activation counts to the level totals,
    /// then resets the room counters.
    /// </summary>
    public void UpdateLevelProgressionData()
    {
        numOfRespawns += numOfRoomRespawns;
        numOfActivations += numOfRoomActivations;
        numOfRoomRespawns = 0;
        numOfRoomActivations = 0;
    }

    /// <summary>
    /// Records the current time as either the level start or end time.
    /// </summary>
    /// <param name="start">
    /// If <see langword="true"/>, records the start time; otherwise, records the end time.
    /// </param>
    public void LevelTime(bool start)
    {
        if(start)
        {
            startTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
        else
        {
            endTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }

    /// <summary>
    /// Creates the final evaluation data for the level using its completion time
    /// and individual room grades, then logs the results.
    /// </summary>
    /// <param name="roomProgressControl">Provides the evaluation grades of individual rooms.</param>
    /// <returns>The final evaluation data for the completed level.</returns>
    public DifficultyData GetFinalLevelData(RoomProgressControl roomProgressControl)
    {

        DateTime dateTime = DateTimeOffset
            .FromUnixTimeMilliseconds(endTime - startTime)
            .UtcDateTime;

        EvaluationGrade[] roomGrades = roomProgressControl.GetRoomsGrades();

        DifficultyData levelData = new DifficultyData(dateTime,roomGrades);

        Logger.Log(
            this,
            SceneManager.GetActiveScene().name,
            "Finished in: " + levelData.GetTimeToString() + "\n"
            + "Room Grades: " + levelData.GetRoomGradesToString() + "\n"
            + "Level Grade: " + levelData.DifficultyGrade.ToDisplayString() + "\n"
            + "NOA: " + numOfActivations.ToString() + "\n"
            + "NOR: " + numOfRespawns.ToString()
            , LogType.SUCCESS);

        return levelData;
    }
}