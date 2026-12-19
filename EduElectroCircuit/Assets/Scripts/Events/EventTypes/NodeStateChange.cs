/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: NodeStateChange
 */

/// <summary>
/// Represents an event indicating a change in the state of a circuit node.
/// </summary>
public class NodeStateChange : EventBaseType
{
    /// <summary>
    /// Identifier of the circuit containing the node.
    /// </summary>
    public NodeCircuit_ID nodeCircuit_ID;

    /// <summary>
    /// Indicates whether the node's value has been updated.
    /// </summary>
    public bool valueUpdate;

    /// <summary>
    /// Initializes a new node state change event.
    /// </summary>
    /// <param name="nodeCircuit_ID">Identifier of the circuit containing the node.</param>
    /// <param name="valueUpdate">Indicates whether the node's value has been updated.</param>
    public NodeStateChange(NodeCircuit_ID nodeCircuit_ID, bool valueUpdate)
    {
        this.nodeCircuit_ID = nodeCircuit_ID;
        this.valueUpdate = valueUpdate;
    }

    /// <summary>
    /// Returns a string representation of the circuit identifier.
    /// </summary>
    /// <returns>A string containing the room and circuit identifiers.</returns>
    public override string DisplayData()
    {
        return "(Room_circuit ID: " + nodeCircuit_ID.roomID + "_" + nodeCircuit_ID.circuitID + ")";
    }
}