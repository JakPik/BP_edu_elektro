/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GenericVoidEventChannel
 */

using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Defines an event channel that raises events without passing data to registered listeners.
/// </summary>
public abstract class GenericVoidEventChannel : ScriptableObject
{
    /// <summary>
    /// Event invoked when this channel raises an event.
    /// </summary>
    public UnityAction OnEventRaised;

    /// <summary>
    /// Logs and raises an event, notifying all registered listeners.
    /// </summary>
    /// <param name="callerName">Name of the object or component raising the event.</param>
    public void RaiseEvent(string callerName)
    {
        Logger.LogEvent(this, callerName + " raises event " + this.name);
        OnEventRaised?.Invoke();
    }
}