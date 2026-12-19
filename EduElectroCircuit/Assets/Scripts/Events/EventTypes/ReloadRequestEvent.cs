/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ReloadRequestEvent
 */

/// <summary>
/// Represents a request to reload a level, indicating whether it is the first load.
/// </summary>
public class ReloadRequestEvent : EventBaseType
{
    /// <summary>
    /// Indicates whether the requested load is the first load.
    /// </summary>
    public bool FirstLoad;

    /// <summary>
    /// Initializes a new reload request event.
    /// </summary>
    /// <param name="firstLoad">Indicates whether this is the first load.</param>
    public ReloadRequestEvent(bool firstLoad)
    {
        FirstLoad = firstLoad;
    }

    /// <summary>
    /// Returns a string representation of the reload request.
    /// </summary>
    /// <returns>A string indicating whether this is the first load.</returns>
    public override string DisplayData()
    {
        return "(First Load: " + FirstLoad.ToString() + ")";
    }
}