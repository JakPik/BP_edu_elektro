/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: CircuitActiveStateEvent
 */

/// <summary>
/// Represents an event indicating a change in the active state of a circuit.
/// </summary>
public class CircuitActiveStateEvent : EventBaseType
{
    /// <summary>
    /// Indicates whether the circuit is currently active.
    /// </summary>
    public bool circuitActive;

    /// <summary>
    /// Identifier of the circuit associated with this event.
    /// </summary>
    public NodeCircuit_ID nodeCircuit_ID;

    /// <summary>
    /// Initializes a new circuit active state event.
    /// </summary>
    /// <param name="circuitActive">Indicates whether the circuit is active.</param>
    /// <param name="nodeCircuit_ID">Identifier of the associated circuit.</param>
    public CircuitActiveStateEvent(bool circuitActive, NodeCircuit_ID nodeCircuit_ID)
    {
        this.circuitActive = circuitActive;
        this.nodeCircuit_ID = nodeCircuit_ID;
    }

    /// <summary>
    /// Returns a string representation of the circuit's active state and identifier.
    /// </summary>
    /// <returns>A string containing the circuit's active state and identifier.</returns>
    public override string DisplayData()
    {
        return "(Circuit Active: " + circuitActive.ToString() + ", " + nodeCircuit_ID + ")";
    }
}