/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: NodeValidationEvent
 */

/// <summary>
/// Represents an event indicating the validation result of a node.
/// </summary>
public class NodeValidationEvent : EventBaseType
{
    /// <summary>
    /// Indicates whether the node passed validation.
    /// </summary>
    public bool Valid;

    /// <summary>
    /// Initializes a new node validation event with the specified result.
    /// </summary>
    /// <param name="valid">Indicates whether the node passed validation.</param>
    public NodeValidationEvent(bool valid)
    {
        Valid = valid;
    }

    /// <summary>
    /// Returns a string representation of the validation result.
    /// </summary>
    /// <returns>A string indicating whether the node is valid.</returns>
    public override string DisplayData()
    {
        return "(Valid: " + Valid.ToString() + ")";
    }
}