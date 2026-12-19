/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomCommandEvent
 */

/// <summary>
/// Represents an event containing a command to be performed on a specific room.
/// </summary>
public class RoomCommandEvent : EventBaseType
{
    /// <summary>
    /// Command to be executed on the room.
    /// </summary>
    public RoomCommand Command;
    
    /// <summary>
    /// Identifier of the room associated with this event.
    /// </summary>
    public int RoomID;

    /// <summary>
    /// Initializes a new room command event.
    /// </summary>
    /// <param name="command">Command to be performed on the room.</param>
    /// <param name="roomID">Identifier of the room associated with the command.</param>
    public RoomCommandEvent(RoomCommand command, int roomID)
    {
        Command = command;
        RoomID = roomID;
    }


    /// <summary>
    /// Returns a string representation of the room command and its associated room identifier.
    /// </summary>
    /// <returns>A string containing the room identifier and command.</returns>
    public override string DisplayData()
    {
        return "(Room " + RoomID + " Command: " + Command.ToString() + ")";
    }
}