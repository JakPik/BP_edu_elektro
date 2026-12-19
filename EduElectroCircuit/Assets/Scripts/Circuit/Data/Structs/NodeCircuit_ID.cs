/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: NodeCircuit_ID
 */

using System;

/// <summary>
/// Represents a unique identifier consisting of a room ID and a circuit ID.
/// </summary>
[Serializable]
public struct NodeCircuit_ID
{
    /// <summary>
    /// Gets or sets the identifier of the room.
    /// </summary>
    public int roomID;

    /// <summary>
    /// Gets or sets the identifier of the circuit.
    /// </summary>
    public int circuitID;

    /// <summary>
    /// Initializes a new instance of the <see cref="NodeCircuit_ID"/> struct.
    /// </summary>
    /// <param name="roomID">The identifier of the room.</param>
    /// <param name="circuitID">The identifier of the circuit. Defaults to 0.</param>
    public NodeCircuit_ID(int roomID, int circuitID = 0)
    {
        this.roomID = roomID;
        this.circuitID = circuitID;
    }

    /// <summary>
    /// Determines whether two node circuit identifiers are equal.
    /// </summary>
    /// <param name="a">The first identifier.</param>
    /// <param name="b">The second identifier.</param>
    /// <returns><see langword="true"/> if both identifiers are equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(NodeCircuit_ID a, NodeCircuit_ID b)
    => a.Equals(b);

    /// <summary>
    /// Determines whether two node circuit identifiers are not equal.
    /// </summary>
    /// <param name="a">The first identifier.</param>
    /// <param name="b">The second identifier.</param>
    /// <returns><see langword="true"/> if the identifiers are not equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(NodeCircuit_ID a, NodeCircuit_ID b)
    => !a.Equals(b);

    /// <summary>
    /// Determines whether the specified object is equal to this identifier.
    /// </summary>
    /// <param name="obj">The object to compare with this identifier.</param>
    /// <returns><see langword="true"/> if the object is a <see cref="NodeCircuit_ID"/> with matching identifiers; otherwise, <see langword="false"/>.</returns>
    public override bool Equals(object obj)
    {
        if (obj is not NodeCircuit_ID other)
            return false;

        return
            roomID == other.roomID && circuitID == other.circuitID;
    }

    /// <summary>
    /// Returns a hash code for this identifier.
    /// </summary>
    /// <returns>A hash code based on the room and circuit identifiers.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(roomID, circuitID);
    }
}