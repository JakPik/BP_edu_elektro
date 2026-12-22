/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomConfigurationDTO
 */

/// <summary>
/// Stores the configuration of a room in a serializable format,
/// including source panels, validation panels, and circuit components.
/// </summary>
[System.Serializable]
public class RoomConfigurationDTO
{
    /// <summary>
    /// Serialized data of the source panels in the room.
    /// </summary>
    public SourcePanelDTO[] sourcePanelDTOs;

    /// <summary>
    /// Serialized data of the validation panels in the room.
    /// </summary>
    public DoorPanelDTO[] doorPanelDTOs;

    /// <summary>
    /// Serialized data of the resistors in the room.
    /// </summary>
    public ResistorDTO[] resistors;

    /// <summary>
    /// Serialized data of the lightbulbs in the room.
    /// </summary>
    public LightbulbDTO[] lightbulbs;

    /// <summary>
    /// Serialized data of the capacitors in the room.
    /// </summary>
    public CapacitorDTO[] capacitors;

    /// <summary>
    /// Serialized data of the inductors in the room.
    /// </summary>
    public InductorDTO[] inductors;
}