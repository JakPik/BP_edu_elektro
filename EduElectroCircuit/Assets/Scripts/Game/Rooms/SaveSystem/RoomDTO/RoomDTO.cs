/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomDTO
 */

/// <summary>
/// Stores a list of room configurations in a serializable format for saving and loading room data.
/// </summary>
[System.Serializable]
public class RoomDTO
{
    /// <summary>
    /// Serialized configurations for each room.
    /// </summary>
    public RoomConfigurationDTO[] roomConfigurations;
}