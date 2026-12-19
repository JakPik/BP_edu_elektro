/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorConditionalValidator
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DoorConditionalValidator : MonoBehaviour
{
    [SerializeField] private List<GenericEventChannel<NodeValidationEvent>> _nodeValidationChannels;
    [SerializeField] private GenericEventChannel<NodeValidationEvent> _nodeValidation;
    [SerializeField] private ConditionalValidationUIPanel _conditionalValidationUIPanel;

    private List<bool> _conditionsValidationState;

    private void Start() 
    {
        _conditionsValidationState = new List<bool>
        {
            false,false,false,false
        };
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
