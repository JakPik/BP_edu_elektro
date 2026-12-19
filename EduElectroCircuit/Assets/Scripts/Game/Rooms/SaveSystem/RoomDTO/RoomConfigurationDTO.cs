/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomConfigurationDTO
 */

[System.Serializable]
public class RoomConfigurationDTO
{
    public SourcePanelDTO[] sourcePanelDTOs;
    public DoorPanelDTO[] doorPanelDTOs;
    public ResistorDTO[] resistors;
    public LightbulbDTO[] lightbulbs;
    public CapacitorDTO[] capacitors;
    public InductorDTO[] inductors;
}