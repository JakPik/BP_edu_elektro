/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelControl
 */

using System.Collections;
using UnityEngine;

/// <summary>
/// Manages level progression, room transitions, respawning, and level completion.
/// Coordinates room data, spawn points, event channels, and level evaluation.
/// </summary>
public class LevelControl : MonoBehaviour
{
    [SerializeField] private RoomProgressControl roomProgressControl;
    [Header("Spawn points")]
    [SerializeField] private GameObject startSpawnPoint;

    [Header("Raised Events")]
    [SerializeField] private GenericEventChannel<ReloadEvent> reload;

    [Header("Event Channels")]
    [SerializeField] private GenericEventChannel<ReloadRequestEvent> reloadRequest;
    [SerializeField] private GenericEventChannel<CircuitActiveStateEvent> circuitActiveStateEventChannel;

    [Header("Control Variables")]
    /// <summary>
    /// Provides access to the active level control instance.
    /// </summary>
    public static LevelControl Instance;

    private Coroutine curCoroutine;
    private LevelProgression levelProgression;

    /// <summary>
    /// Initializes level progression and persistent data.
    /// Ensures that only one active instance of LevelControl exists.
    /// </summary>
    void Awake()
    {
        levelProgression = new LevelProgression();
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            PersistanceManager.InitPersistance();
            StartCoroutine(PersistanceManager.LoadingLevel());
            Instance = this;
        }
    }

    /// <summary>
    /// Starts the initial level loading process.
    /// </summary>
    void Start()
    {
        curCoroutine = StartCoroutine(LevelLoading(true));
    }

    /// <summary>
    /// Finalizes the level, saves the final room and progression data,
    /// calculates the level evaluation, and notifies the UI.
    /// </summary>
    public void EndLevel()
    {
        levelProgression.LevelTime(false);
        roomProgressControl.SaveRoomStates(
            levelProgression.CurrentRoomID,
            levelProgression.HighestRoomID,
            levelProgression.numOfRoomActivations,
            levelProgression.numOfRoomRespawns,
            true
        );

        levelProgression.UpdateLevelProgressionData();
        DifficultyData levelData = levelProgression.GetFinalLevelData(roomProgressControl);

        PersistanceManager.UpdateLevelData(levelData);

        GameUIControl.Instance.OnLevelEnd(levelData, PersistanceManager.GetLevelImprovements());
    }

    /// <summary>
    /// Updates the player's next spawn point and room identifier.
    /// Saves the previous room's progress and updates the level progression data.
    /// </summary>
    /// <param name="spawnPoint">Spawn point to use for the next respawn.</param>
    /// <param name="roomID">Identifier of the room associated with the spawn point.</param>
    public void SetNextSpawnPoint(GameObject spawnPoint, int roomID)
    {
        int previousRoomID = levelProgression.CurrentRoomID;
        levelProgression.UpdateLevelProgression(spawnPoint, roomID);
        roomProgressControl.SaveRoomStates(
            previousRoomID,
            levelProgression.HighestRoomID,
            levelProgression.numOfRoomActivations, 
            levelProgression.numOfRoomRespawns
        );

        levelProgression.UpdateLevelProgressionData();
    }

    void OnEnable()
    {
        reloadRequest.OnEventRaised += OnReloadRequest;
        circuitActiveStateEventChannel.OnEventRaised += OnCircuitActive;
    }

    void OnDisable()
    {
        reloadRequest.OnEventRaised -= OnReloadRequest;
        circuitActiveStateEventChannel.OnEventRaised -= OnCircuitActive;
    }

    private void OnCircuitActive(CircuitActiveStateEvent @event)
    {
        if(@event.circuitActive && @event.nodeCircuit_ID.roomID == levelProgression.CurrentRoomID)
        {
             levelProgression.numOfRoomActivations++;
        }
    }

    private void OnReloadRequest(ReloadRequestEvent @event)
    {
        if (curCoroutine != null) return;
        curCoroutine = StartCoroutine(LevelLoading(@event.FirstLoad));
    }

    /// <summary>
    /// Executes the initial loading or respawn process according to the specified flag.
    /// </summary>
    /// <param name="firstLoad">
    /// Determines whether the initial level loading process should be performed
    /// instead of respawning.
    /// </param>
    private IEnumerator LevelLoading(bool firstLoad)
    {
        reload.RaiseEvent(
            new ReloadEvent(
                LevelLoadingStates.LOADING_START),
            name
        );
        if (firstLoad)
        {
            yield return StartCoroutine(LevelEnterInit());
        }
        else
        {
            yield return StartCoroutine(Respawn());
        }
    }

    /// <summary>
    /// Loads room data, resets level progression, initializes the spawn point,
    /// and prepares the level for gameplay.
    /// </summary>
    private IEnumerator LevelEnterInit()
    {
        yield return StartCoroutine(roomProgressControl.LoadRoomData());

        levelProgression.ResetLevelProgression(startSpawnPoint);
        reload.RaiseEvent(
            new ReloadEvent(
                LevelLoadingStates.LOADING_DATA_TRANSFER,
                levelProgression.CurspawnPoint.transform,
                null),
            name
        );

        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(GameUIControl.Instance.Fade(false));
        levelProgression.LevelTime(true);
        curCoroutine = null;
        reload.RaiseEvent(
            new ReloadEvent(
                LevelLoadingStates.LOADING_FINISHED),
            name
        );
    }

    /// <summary>
    /// Handles the respawn process, including recording the respawn,
    /// restoring the spawn point, and reloading room data.
    /// </summary>
    private IEnumerator Respawn()
    {
        levelProgression.numOfRoomRespawns++;
        yield return StartCoroutine(GameUIControl.Instance.Fade(true));

        reload.RaiseEvent(
            new ReloadEvent(
                LevelLoadingStates.LOADING_DATA_TRANSFER,
                levelProgression.CurspawnPoint.transform,
                levelProgression.CurspawnPoint),
            name
        );
        StartCoroutine(roomProgressControl.ReloadRooms(levelProgression.HighestRoomID));

        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(GameUIControl.Instance.Fade(false));
        curCoroutine = null;
        reload.RaiseEvent(
            new ReloadEvent(
                LevelLoadingStates.RELOAD_FINISHED),
            name
        );
    }
}
