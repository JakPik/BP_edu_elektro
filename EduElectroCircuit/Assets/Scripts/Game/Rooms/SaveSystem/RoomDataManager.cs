/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomDataManager
 */

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Provides methods for saving and loading circuit component configurations and states in a room.
/// </summary>
public static class RoomDataManager
{
    /// <summary>
    /// Saves the circuit components in the specified container into the room configuration data.
    /// </summary>
    /// <param name="componentContainer">Container holding the circuit components to serialize.</param>
    /// <param name="roomConfigurationDTO">Room configuration object in which the serialized component data is stored.</param>
    public static void SaveComponentSetUp(Transform componentContainer, RoomConfigurationDTO roomConfigurationDTO)
    {
        List<ResistorDTO> resistorDTOs = new List<ResistorDTO>();
        List<LightbulbDTO> lightbulbDTOs = new List<LightbulbDTO>();
        List<CapacitorDTO> capacitorDTOs = new List<CapacitorDTO>();
        List<InductorDTO> inductorDTOs = new List<InductorDTO>();
        foreach(Transform child in componentContainer)
        {
            if(child.TryGetComponent(out Resistor resistor))
            {
                resistorDTOs.Add(new ResistorDTO(resistor));
                continue;
            }
            if(child.TryGetComponent(out Lightbulb lightbulb))
            {
                lightbulbDTOs.Add(new LightbulbDTO(lightbulb));
            }
            if(child.TryGetComponent(out Capacitor capacitor))
            {
                capacitorDTOs.Add(new CapacitorDTO(capacitor));
            }
            if(child.TryGetComponent(out Inductor inductor))
            {
                inductorDTOs.Add(new InductorDTO(inductor));
            }
        }
        roomConfigurationDTO.resistors = resistorDTOs.ToArray();
        roomConfigurationDTO.lightbulbs = lightbulbDTOs.ToArray();
        roomConfigurationDTO.capacitors = capacitorDTOs.ToArray();
        roomConfigurationDTO.inductors = inductorDTOs.ToArray();
    }
    
    /// <summary>
    /// Loads circuit components from the specified DTOs into the given container.
    /// </summary>
    /// <typeparam name="T">Type of circuit component to load.</typeparam>
    /// <typeparam name="U">Type of DTO containing the component data.</typeparam>
    /// <param name="componentDTOs">Serialized data of the components to load.</param>
    /// <param name="componentsContainer">Container to which the loaded components are added.</param>
    /// <returns>An array of the loaded circuit components, or an empty array if no DTOs are provided.</returns>
    public static T[] LoadComponentSetUp<T, U>(U[] componentDTOs, Transform componentsContainer)
        where T: CircuitComponent
        where U: ComponentDTO
    {
        if(componentDTOs == null) return new T[0];
        T[] components = new T[componentDTOs.Length];
        int componentLoadID = 0;
        foreach(U componentDTO in componentDTOs)
        {
            GameObject obj = componentDTO.ToGameObject(componentsContainer);
            components[componentLoadID] = obj.GetComponent<T>();
            componentLoadID++;
        }
        return components;
    }

    /// <summary>
    /// Saves the current state of each specified circuit component.
    /// </summary>
    /// <typeparam name="T">Type of circuit component to save.</typeparam>
    /// <param name="components">Circuit components whose current states should be saved.</param>
    public static void SaveComponentsCurrentState<T>(T[] components)
        where T: CircuitComponent
    {
        foreach(T component in components)
        {
            component.SaveCurrentState();
        }
    }
}