/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: EventBaseType
 */

/// <summary>
/// Defines the base class for events and provides a method for retrieving their string representation.
/// </summary>
public abstract class EventBaseType
{
    /// <summary>
    /// Returns a string representation of the event's data.
    /// </summary>
    /// <returns>A string containing information about the event.</returns>
    public abstract string DisplayData();
}