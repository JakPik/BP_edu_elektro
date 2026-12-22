/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorLockControl
 */

using UnityEngine;

/// <summary>
/// Controls the lock state of a room's doors and synchronizes it across
/// associated UI panels. Handles lock state changes, saving, reloading, and resetting.
/// </summary>
public class DoorLockControl: MonoBehaviour
{
    [SerializeField] private int _roomID;
    [SerializeField] private InteractiveDoorUIPanel[] _interactiveDoorUIPanel;
    [SerializeField] private GenericEventChannel<NodeValidationEvent> _doorSignal;
    [SerializeField] private bool _defaulUnlockState;
    [SerializeField] private GenericEventChannel<RoomCommandEvent> _roomCommandEventChannel;
    private bool _unlocked;
    private bool _unlockedSave;

    /// <summary>
    /// Initializes the default lock state, connects the door UI panels,
    /// and applies the initial lock state.
    /// </summary>
    void Start()
    {
        _unlocked = _defaulUnlockState;
        _unlockedSave = _defaulUnlockState;
        foreach(InteractiveDoorUIPanel doorUIPanel in _interactiveDoorUIPanel)
        {
            doorUIPanel.InitDoorUIPanel(this);
        }
        ChangeDoorLockState(_unlocked);
        LockStateChange(_unlocked, null);
    }

    /// <summary>
    /// Sends a door lock state change through the node validation event channel.
    /// </summary>
    /// <param name="unlocked">Whether the door should be unlocked.</param>
    public void ChangeDoorLockState(bool unlocked)
    {
        _doorSignal?.RaiseEvent(new NodeValidationEvent(unlocked), this.name);
    }

    /// <summary>
    /// Synchronizes the lock state across all associated door UI panels,
    /// excluding the panel that initiated the change.
    /// </summary>
    /// <param name="unlocked">The updated lock state.</param>
    /// <param name="initiator">The UI panel that initiated the change, if any.</param>
    public void LockStateChange(bool unlocked, InteractiveDoorUIPanel initiator)
    {
        _unlocked = unlocked;
        foreach(InteractiveDoorUIPanel doorUIPanel in _interactiveDoorUIPanel)
        {
            if(doorUIPanel != initiator) {
                doorUIPanel.UpdateLockState(unlocked);
            }
        }
    }

    /// <summary>
    /// Saves the current door lock state for later restoration.
    /// </summary>
    public void LockStateSave()
    {
        _unlockedSave = _unlocked;
    }

    /// <summary>
    /// Restores the previously saved lock state and updates the associated UI panels.
    /// </summary>
    public void LockStateReload()
    {
        _unlocked = _unlockedSave;
        ChangeDoorLockState(_unlocked);
        LockStateChange(_unlocked, null);
    }

    /// <summary>
    /// Resets the door lock state and saved state to the configured default,
    /// then updates the associated UI panels.
    /// </summary>
    public void LockStateReset()
    {
        _unlocked = _defaulUnlockState;
        _unlockedSave = _defaulUnlockState;
        ChangeDoorLockState(_unlocked);
        LockStateChange(_unlocked, null);
    }

    public void OnEnable()
    {
        _roomCommandEventChannel.OnEventRaised += OnRoomCommand;
    }

    public void OnDisable()
    {
        _roomCommandEventChannel.OnEventRaised -= OnRoomCommand;
    }

    /// <summary>
    /// Handles room commands matching this controller's room ID,
    /// executing the corresponding save, reload, or reset operation.
    /// </summary>
    /// <param name="event">The room command event to process.</param>
    protected void OnRoomCommand(RoomCommandEvent @event)
    {
        if(@event.RoomID != _roomID) return;
        switch(@event.Command)
        {
            case RoomCommand.RELOAD:
                LockStateReload();
                break;
            case RoomCommand.RESET:
                LockStateReset();
                break;
            case RoomCommand.SAVE:
                LockStateSave();
            break;
        }
    }
}