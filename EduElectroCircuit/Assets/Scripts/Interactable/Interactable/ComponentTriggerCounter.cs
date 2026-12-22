/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ComponentTriggerCounter
 */

using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Tracks the net number of components passing through a corridor trigger.
/// Increments the count when components pass in one direction and decrements
/// it when they pass in the opposite direction. Supports saving, reloading,
/// and resetting the count through room commands.
/// </summary>
public class ComponentTriggerCounter: ColliderDrawUtil
{
    [SerializeField] private int _roomID;
    [SerializeField] private int _maxNumberOfComponents;
    [SerializeField] private int _startValue;
    [SerializeField] private GenericEventChannel<RoomCommandEvent> _roomCommandChannel;
    [SerializeField] private UnityEvent<string, LabelStyles> _countUpdate;
    private int _savedValue;
    private int _currentCount;

    /// <summary>
    /// Initializes the counter to the configured starting value
    /// and updates the display.
    /// </summary>
    public void Start()
    {
        _currentCount = _startValue;
        CountUpdate();
    }

    public void OnEnable()
    {
        _roomCommandChannel.OnEventRaised +=OnRoomCommand;
    }

    public void OnDisable()
    {
        _roomCommandChannel.OnEventRaised -= OnRoomCommand;
    }

    /// <summary>
    /// Handles room commands matching this counter's room identifier.
    /// Executes the corresponding save, reload, or reset operation.
    /// </summary>
    /// <param name="event">Room command event to handle.</param>
    private void OnRoomCommand(RoomCommandEvent @event)
    {
        if(@event.RoomID != _roomID) return;
        switch(@event.Command)
        {
            case RoomCommand.RELOAD:
                OnReload();
                break;
            case RoomCommand.RESET:
                OnReset();
                break;
            case RoomCommand.SAVE:
                OnSave();
            break;
        }
    }

    private void OnReset()
    {
        _currentCount = _startValue;
        CountUpdate();
    }

    private void OnReload()
    {
        _currentCount = _savedValue;
        CountUpdate();
    }

    private void OnSave()
    {
        _savedValue = _currentCount;
    }

    private void CountUpdate()
    {
        LabelStyles labelStyle = _currentCount == 0? LabelStyles.ERROR:
                                 _currentCount < _maxNumberOfComponents? LabelStyles.PARAMETER: LabelStyles.SUCCESS;
        _countUpdate.Invoke(_currentCount.ToString() + "/" + _maxNumberOfComponents.ToString(), labelStyle);
    }

    /// <summary>
    /// Updates the directional passage count when a component exits the trigger.
    /// Increments the count when passing in the trigger's forward direction
    /// and decrements it when passing in the opposite direction.
    /// </summary>
    /// <param name="other">Collider of the component passing through the trigger.</param>
    void OnTriggerExit(Collider other)
    {
        if(other.tag != "Component") return;
        Vector3 directionOfExit = other.transform.position - transform.position;
        directionOfExit = directionOfExit.normalized;
        float scalar = Vector3.Dot(directionOfExit, transform.forward) / Vector3.Dot(transform.forward, transform.forward);
        directionOfExit = (scalar * transform.forward).normalized;
        if(Vector3.Dot(directionOfExit, transform.forward) > 0)
        {
            _currentCount++;
        }
        else
        {
            _currentCount--;
        }
        CountUpdate();
    }
}