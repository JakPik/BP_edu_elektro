/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ResistorDTO
 */

using UnityEngine;

/// <summary>
/// Stores resistor data in a serializable format for saving and loading circuit components.
/// </summary>
[System.Serializable]
public class ResistorDTO: ComponentDTO
{
    /// <summary>
    /// Resistance value of the resistor.
    /// </summary>
    public ComplexFloat resistance;

    /// <summary>
    /// Creates a serializable resistor data object from the specified resistor.
    /// </summary>
    /// <param name="resistor">Resistor data to serialize.</param>
    public ResistorDTO(Resistor resistor)
    {
        name = resistor.transform.name;
        position = resistor.transform.localPosition;
        resistance = resistor.GetResistorResistance();
    }

    protected override GameObject CreateInstance(Transform componentsParent)
    {
        GameObject obj = CreateComponent<Resistor>(componentsParent);
        ResetComponent(obj);
        return obj;
    }

    protected override void ResetComponent(GameObject obj)
    {
        Resistor resistorComponent = obj.GetComponent<Resistor>();
        resistorComponent.LoadResistor(resistance);
    }
}