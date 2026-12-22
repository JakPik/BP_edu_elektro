/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorConditionalValidator
 */

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Monitors multiple node validation conditions and determines whether all
/// conditions have been satisfied. Updates the validation UI and broadcasts
/// the combined validation result through an event channel.
/// </summary>
public class DoorConditionalValidator : MonoBehaviour
{
    [SerializeField] private List<GenericEventChannel<NodeValidationEvent>> _nodeValidationChannels;
    [SerializeField] private GenericEventChannel<NodeValidationEvent> _nodeValidation;
    [SerializeField] private ConditionalValidationUIPanel _conditionalValidationUIPanel;

    private List<bool> _conditionsValidationState;

    /// <summary>
    /// Initializes all validation conditions as invalid
    /// and updates the validation UI.
    /// </summary>
    private void Start() 
    {
        _conditionsValidationState = Enumerable.Repeat(false, _nodeValidationChannels.Count).ToList();
        _conditionalValidationUIPanel.SetData(_conditionsValidationState);
    }

    private readonly List<UnityAction<NodeValidationEvent>> _callbacks = new();

    void OnEnable()
    {
        int id = 0;

        foreach (GenericEventChannel<NodeValidationEvent> channel in _nodeValidationChannels)
        {
            int currentId = id;

            UnityAction<NodeValidationEvent> callback =
                @event => NodeValidation(@event, currentId);

            channel.OnEventRaised += callback;
            _callbacks.Add(callback);

            id++;
        }
    }

    void OnDisable()
    {
        for (int i = 0; i < _nodeValidationChannels.Count; i++)
        {
            _nodeValidationChannels[i].OnEventRaised -= _callbacks[i];
        }

        _callbacks.Clear();
    }

    private void NodeValidation(NodeValidationEvent @event, int id)
    {
        _conditionsValidationState[id] = @event.Valid;
        _nodeValidation.RaiseEvent(new NodeValidationEvent(!_conditionsValidationState.Contains(false)), this.name);
        _conditionalValidationUIPanel.SetData(_conditionsValidationState);
    }
}
