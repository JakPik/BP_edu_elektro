/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomProgressControl
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages saving, loading, and reloading room configurations and component states.
/// Coordinates room progression, tracks room evaluation grades, and handles
/// room data persistence for the active level.
/// </summary>
public class RoomProgressControl : MonoBehaviour
{
    /// <summary>
    /// Identifier of the room configuration save slot.
    /// </summary>
    public int saveID;
    [SerializeField] private LevelDifficulty _levelDifficulty;
    [SerializeField] private RoomControl[] rooms;
    private RoomDTO roomData = null;

    /// <summary>
    /// Loads room configurations for the active scene and selected difficulty.
    /// Applies the full room setup during normal loading or loads component setups
    /// only when a specific save identifier is provided.
    /// </summary>
    /// <param name="loadID">
    /// Optional identifier of the room configuration to load.
    /// If <see langword="null"/>, a random configuration is selected from a list for the specified difficulty.
    /// </param>
        /// <returns>An enumerator for executing the loading process as a coroutine.</returns>
    public IEnumerator LoadRoomData(int? loadID = null)
    {
        roomData = JsonManager.LoadRoomDTOJson(SceneManager.GetActiveScene().name, loadID, loadID == null? PersistanceManager.GetLevelDifficulty() : _levelDifficulty);
        if(roomData != null)
        {
            int roomLoadId = 0;
            foreach(RoomConfigurationDTO roomConfigurationDTO in roomData.roomConfigurations)
            {
                if(loadID == null)
                {
                    rooms[roomLoadId].LoadComponentSetUp(roomConfigurationDTO);
                }
                else
                {
                    rooms[roomLoadId].LoadSetUp(roomConfigurationDTO);
                }
                roomLoadId++;
                yield return null;
            }
        }
    }

    /// <summary>
    /// Reloads the rooms preceding the specified room, respecting their returnability.
    /// Stops when it reaches a room that cannot be returned to.
    /// </summary>
    /// <param name="roomID">Identifier of the room from which the reload process starts.</param>
    /// <returns>An enumerator for executing the reload process as a coroutine.</returns>
    public IEnumerator ReloadRooms(int roomID)
    {
        if(roomID != 0)
        {
            for(int i = roomID - 1; i >= 0; i--)
            {
                if(i != roomID - 1 && !rooms[i].GetIsReturnable()) break;
                rooms[i].ReloadComponets();
                yield return null;
            }
        }
    }

    /// <summary>
    /// Saves the current states of relevant rooms and updates the evaluation data
    /// of the previously visited room. Handles level completion separately.
    /// </summary>
    /// <param name="previousRoomID">Identifier of the previously visited room.</param>
    /// <param name="saveRoomID">Identifier of the room from which the save process starts.</param>
    /// <param name="numberOfActivations">Number of circuit activations to add to the previous room's evaluation.</param>
    /// <param name="numberOfRespawns">Number of room reloads to add to the previous room's evaluation.</param>
    /// <param name="levelEnd">
    /// Indicates whether the level is ending. If <see langword="true"/>, only the specified room's
    /// evaluation and component states are saved.
    /// </param>
    public void SaveRoomStates(int previousRoomID, int saveRoomID, int numberOfActivations, int numberOfRespawns, bool levelEnd = false)
    {
        if(levelEnd)
        {
            rooms[saveRoomID-1].UpdateGradeValues(numberOfActivations, numberOfRespawns);
            rooms[saveRoomID-1].SaveComponents();
            return;
        }
        if(saveRoomID != 0)
        {
            for(int i = saveRoomID - 1; i >= 0; i--)
            {
                if(i == previousRoomID - 1)
                {
                    rooms[i].UpdateGradeValues(numberOfActivations, numberOfRespawns);
                    rooms[i].SaveComponents();
                }
                if(i != saveRoomID - 1 &&!rooms[i].GetIsReturnable()) break;
                rooms[i].SaveComponents();
            }
        }
    }

    /// <summary>
    /// Saves the current configuration of all rooms in the active scene
    /// to persistent room storage.
    /// </summary>
    public void SaveRoomData()
    {
        int roomSaveId = 0;
        roomData = new RoomDTO{
            roomConfigurations = new RoomConfigurationDTO[rooms.Length]
        };
        foreach(RoomControl room in rooms)
        {
            roomData.roomConfigurations[roomSaveId] = room.SaveComponentSetUp();
            roomSaveId++;
        }
        JsonManager.SaveRoomDTOJson(SceneManager.GetActiveScene().name, roomData, saveID, _levelDifficulty);
    }

    /// <summary>
    /// Gets the evaluation grades of all rooms in the active scene.
    /// </summary>
    /// <returns>An array containing the evaluation grade of each room.</returns>
    public EvaluationGrade[] GetRoomsGrades()
    {
        List<EvaluationGrade> roomGrades = new List<EvaluationGrade>();
        foreach(RoomControl room in rooms)
        {
            roomGrades.Add(room.GetRoomGrade());
        }
        return roomGrades.ToArray();
    }

    [ContextMenu("Save Components")]
    private void SaveCurrentRoomData()
    {
        SaveRoomData();
    }

    [ContextMenu("Load Components")]
    private void LoadSpecificRoomData()
    {
        StartCoroutine(LoadRoomData(saveID));
    }
}
