/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GenericEventChannel
 */

using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Defines a generic event channel that passes event data of type <typeparamref name="T"/>
/// to registered listeners.
/// </summary>
public abstract class GenericEventChannel<T> : ScriptableObject
{
    /// <summary>
    /// Event invoked when this channel raises an event.
    /// </summary>
    public UnityAction<T> OnEventRaised;

    /// <summary>
    /// Logs and raises an event, notifying all registered listeners.
    /// </summary>
    /// <param name="parameter">Data passed to the event listeners.</param>
    /// <param name="callerName">Name of the object or component raising the event.</param>
    public void RaiseEvent(T parameter, string callerName)
    {
        EventBaseType eventBase = null;
        if (parameter is EventBaseType baseType) eventBase = baseType;

        Logger.LogEvent(this, callerName + " raises event " + this.name + " and sends values " + eventBase?.DisplayData());
        OnEventRaised?.Invoke(parameter);
    }
}