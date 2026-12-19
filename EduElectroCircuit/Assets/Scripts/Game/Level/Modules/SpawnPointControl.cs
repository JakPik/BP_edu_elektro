/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: SpawnPointControl
 */

using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Controls a spawn point trigger that updates the player's respawn location
/// when entered. Supports activation through validation events and resetting
/// its state during level reloads.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class SpawnPointControl : ColliderDrawUtil
{
    [SerializeField] private int roomID;
    [SerializeField] private bool _startActive = true;
    [SerializeField] private GenericEventChannel<ReloadEvent> reload;
    [SerializeField] private GenericEventChannel<NodeValidationEvent> _validationChannel;
    [SerializeField] private bool multiTrigger = false;

    private bool _activeState;
    private bool _disabled;

    /// <summary>
    /// Initializes the spawn point state, determines its room identifier
    /// from its parent object's name, and updates its collider.
    /// </summary>
    void Awake()
    {
        _activeState = _startActive;
        _disabled = false;
        try {
            roomID = int.Parse(Regex.Match(this.transform.parent.name, @"-?\d+").Value);
        }
        catch
        {
            roomID = 0;
        }
        SetColliderState(_activeState);
    }

    /// <summary>
    /// Updates the player's next spawn point when the player enters the trigger.
    /// Disables the trigger afterward if multiple activations are not allowed.
    /// </summary>
    /// <param name="other">Collider that entered the trigger.</param>
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LevelControl.Instance.SetNextSpawnPoint(this.gameObject,roomID);
            if(!multiTrigger) {
                SetColliderState(false);
                _disabled = true;
            }
        }
    }

    void OnEnable()
    {
        reload.OnEventRaised += OnReload;
        if(_validationChannel == null) return;
        _validationChannel.OnEventRaised += OnValidation;
    }

    void OnDisable()
    {
        reload.OnEventRaised -= OnReload;
        if(_validationChannel == null) return;
        _validationChannel.OnEventRaised -= OnValidation;
    }

    private void OnValidation(NodeValidationEvent @event)
    {
        _activeState = @event.Valid;
        SetColliderState(_activeState);
    }

    private void SetColliderState(bool enabled)
    {
        if(_disabled) return;
        GetComponent<BoxCollider>().enabled = enabled;
    }

    private void OnReload(ReloadEvent @event)
    {
        if (@event.LoadingState == LevelLoadingStates.LOADING_DATA_TRANSFER && @event.SpawnReference == null)
        {
            _activeState = _startActive;
            _disabled = false;
            SetColliderState(_activeState);
        }
    }
}
