/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomControl
 */

using UnityEngine;
using System.Text.RegularExpressions;

/// <summary>
/// Manages room configuration, circuit components, and evaluation progress.
/// Coordinates room-related actions by broadcasting commands to registered listeners.
/// </summary>
public class RoomControl: MonoBehaviour
{
    [SerializeField] private int minimumOfActivations;
    [SerializeField] private bool isReturnable;
    [SerializeField] private Transform componentsContainer;
    [SerializeField] private Node_Source[] node_Source;
    [SerializeField] private Node_Validation[] node_Validation;
    [Header("Raised Events")]
    [SerializeField] private GenericEventChannel<RoomCommandEvent> _roomCommandEventChannel;
    [SerializeField] private GenericEventChannel<CircuitActiveStateEvent> circuitActiveStateEventChannel;

    private Resistor[] _resistors;
    private Lightbulb[] _lightbulbs;
    private Capacitor[] _capacitors;
    private Inductor[] _inductors;
    private int _roomID;
    private EvaluationGrade _grade;

    private int _numberOfActivations;
    private int _numberOfReloads;

    private void Awake() {
        _roomID = int.Parse(Regex.Match(this.name, @"-?\d+").Value);
    }

    /// <summary>
    /// Loads the specified room configuration, applies source and validation panel data,
    /// initializes circuit components, and resets the room's evaluation counters.
    /// </summary>
    /// <param name="roomConfigurationDTO">Serialized configuration data to load into the room.</param>
    public void LoadComponentSetUp(RoomConfigurationDTO roomConfigurationDTO)
    {
        if(roomConfigurationDTO == null) {
            Logger.Log(this, "Set up Load", "No data to be loaded!", LogType.WARNING);
        };
        
        circuitActiveStateEventChannel.RaiseEvent(new CircuitActiveStateEvent(false, new NodeCircuit_ID(_roomID) ), this.name);

        for(int i = 0; i < roomConfigurationDTO.sourcePanelDTOs.Length; i++)
        {
            roomConfigurationDTO.sourcePanelDTOs[i].DTO_ToSourceNode(node_Source[i]);
        }
        
        for(int i = 0; i < roomConfigurationDTO.doorPanelDTOs.Length; i++)
        {
            roomConfigurationDTO.doorPanelDTOs[i].DTO_ToValidationNode(node_Validation[i]);
        }

        LoadLocalComponentLists(roomConfigurationDTO);
        
        _numberOfActivations = 0;
        _numberOfReloads = 0;

        _roomCommandEventChannel.RaiseEvent(new RoomCommandEvent(RoomCommand.RESET, _roomID), this.name);
    }

    private void LoadLocalComponentLists(RoomConfigurationDTO roomConfigurationDTO)
    {
        _resistors = RoomDataManager.LoadComponentSetUp<Resistor, ResistorDTO>(roomConfigurationDTO.resistors, componentsContainer);
        _lightbulbs = RoomDataManager.LoadComponentSetUp<Lightbulb, LightbulbDTO>(roomConfigurationDTO.lightbulbs, componentsContainer);
        _capacitors = RoomDataManager.LoadComponentSetUp<Capacitor, CapacitorDTO>(roomConfigurationDTO.capacitors, componentsContainer);
        _inductors = RoomDataManager.LoadComponentSetUp<Inductor, InductorDTO>(roomConfigurationDTO.inductors, componentsContainer);
        foreach(Lightbulb lightbulb in _lightbulbs)
        {
            lightbulb.SetData(ComponentControlState.REPAIR, new ComplexFloat(),new ComplexFloat(),new ComplexFloat(), false);    
        }
    }

    /// <summary>
    /// Reloads the state of all circuit components and resets the circuit active state.
    /// Notifies listeners that the room has been reloaded.
    /// </summary>
    public void ReloadComponets()
    {
        circuitActiveStateEventChannel.RaiseEvent(new CircuitActiveStateEvent(false, new NodeCircuit_ID(_roomID) ), this.name);
        foreach(Resistor resistor in _resistors)
        {
            resistor.ReloadComponentState();            
        }
        foreach(Lightbulb lightbulb in _lightbulbs)
        {
            lightbulb.ReloadComponentState();
            lightbulb.SetData(ComponentControlState.REPAIR, new ComplexFloat(),new ComplexFloat(),new ComplexFloat(), false);    
        }
        foreach(Capacitor capacitor in _capacitors)
        {
            capacitor.ReloadComponentState();            
        }
        foreach(Inductor inductor in _inductors)
        {
            inductor.ReloadComponentState();
        }

        _roomCommandEventChannel.RaiseEvent(new RoomCommandEvent(RoomCommand.RELOAD, _roomID), this.name);
    }

    /// <summary>
    /// Creates and returns a serialized configuration of the room's source panels,
    /// validation panels, and circuit components.
    /// </summary>
    /// <returns>Room configuration data containing the current component setup.</returns>
    public RoomConfigurationDTO SaveComponentSetUp()
    {
        RoomConfigurationDTO roomConfigurationDTO = new RoomConfigurationDTO();

        SourcePanelDTO[] sourcePanelDTOs = new SourcePanelDTO[node_Source.Length];
        for(int i = 0; i < node_Source.Length; i++)
        {
            sourcePanelDTOs[i] = new SourcePanelDTO(node_Source[i]);
        }

        DoorPanelDTO[] doorPanelDTOs = new DoorPanelDTO[node_Validation.Length];
        for(int i = 0; i < node_Validation.Length; i++)
        {
            doorPanelDTOs[i] = new DoorPanelDTO(node_Validation[i]);
        }
        roomConfigurationDTO.doorPanelDTOs = doorPanelDTOs;
        roomConfigurationDTO.sourcePanelDTOs = sourcePanelDTOs;

        RoomDataManager.SaveComponentSetUp(componentsContainer, roomConfigurationDTO);
        return roomConfigurationDTO;
    }

    /// <summary>
    /// Saves the current state of all circuit components in the room
    /// and notifies listeners that the room data has been saved.
    /// </summary>
    public void SaveComponents()
    {
        _roomCommandEventChannel.RaiseEvent(new RoomCommandEvent(RoomCommand.SAVE, _roomID), this.name);
        RoomDataManager.SaveComponentsCurrentState(_resistors);
        RoomDataManager.SaveComponentsCurrentState(_lightbulbs);
        RoomDataManager.SaveComponentsCurrentState(_capacitors);
        RoomDataManager.SaveComponentsCurrentState(_inductors);
    }

    /// <summary>
    /// Updates the room's activation and reload counters and recalculates its evaluation grade.
    /// </summary>
    /// <param name="numberOfActivations">Number of circuit activations to add to the room's counter.</param>
    /// <param name="numberOfReloads">Number of room reloads to add to the room's counter.</param>
    public void UpdateGradeValues(int numberOfActivations, int numberOfReloads)
    {
        _numberOfActivations += numberOfActivations;
        _numberOfReloads += numberOfReloads;
        _grade = LevelEvaluation.GetRoomGrade(_numberOfActivations, _numberOfReloads, minimumOfActivations);
    }

    /// <summary>
    /// Determines whether the room can be returned to after leaving it.
    /// </summary>
    /// <returns><see langword="true"/> if the room is returnable; otherwise, <see langword="false"/>.</returns>
    public bool GetIsReturnable() => isReturnable;

    /// <summary>
    /// Gets the current evaluation grade of the room.
    /// </summary>
    /// <returns>The room's current evaluation grade.</returns>
    public EvaluationGrade GetRoomGrade() => _grade;

    #region Debug Inspector Call Functions

    /// <summary>
    /// Loads the specified component configuration into the room for debugging purposes.
    /// Resets the room's activation and reload counters.
    /// </summary>
    /// <param name="roomConfigurationDTO">Serialized configuration data to load.</param>
    public void LoadSetUp(RoomConfigurationDTO roomConfigurationDTO)
    {
        circuitActiveStateEventChannel.RaiseEvent(new CircuitActiveStateEvent(false, new NodeCircuit_ID(_roomID) ), this.name);

        LoadLocalComponentLists(roomConfigurationDTO);
        
        _numberOfActivations = 0;
        _numberOfReloads = 0;

        _roomCommandEventChannel.RaiseEvent(new RoomCommandEvent(RoomCommand.RESET, _roomID), this.name);
    }

    [ContextMenu("Save Components")]
    private void SaveSetUp()
    {
        SaveComponentSetUp();
    }
    #endregion
}