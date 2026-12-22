/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: CapacitorDTO
 */

using UnityEngine;

/// <summary>
/// Stores capacitor data in a serializable format for saving and loading circuit components.
/// </summary>
[System.Serializable]
public class CapacitorDTO: ComponentDTO
{
    /// <summary>
    /// Capacitance value of the capacitor.
    /// </summary>
    public float capacitance;

    /// <summary>
    /// Creates a serializable capacitor data object from the specified capacitor.
    /// </summary>
    /// <param name="capacitor">Capacitor data to serialize.</param>
    public CapacitorDTO(Capacitor capacitor)
    {
        name = capacitor.transform.name;
        position = capacitor.transform.localPosition;
        capacitance = capacitor.GetCapacitance();
    }

    protected override GameObject CreateInstance(Transform componentsParent)
    {
        GameObject obj = CreateComponent<Capacitor>(componentsParent);
        ResetComponent(obj);
        return obj;
    }

    protected override void ResetComponent(GameObject obj)
    {
        Capacitor capacitorComponent = obj.GetComponent<Capacitor>();
        capacitorComponent.LoadCapacitor(capacitance);
    }
}