/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InductorDTO
 */

using UnityEngine;

/// <summary>
/// Stores inductor data in a serializable format for saving and loading circuit components.
/// </summary>
[System.Serializable]
public class InductorDTO: ComponentDTO
{
    /// <summary>
    /// Inductance value of the inductor.
    /// </summary>
    public float inductance;

    /// <summary>
    /// Number of turns in the inductor coil.
    /// </summary>
    public int numberOfTurns;

    /// <summary>
    /// Creates a serializable inductor data object from the specified inductor.
    /// </summary>
    /// <param name="inductor">Inductor data to serialize.</param>
    public InductorDTO(Inductor inductor)
    {
        name = inductor.transform.name;
        position = inductor.transform.localPosition;
        inductance = inductor.GetInductance();
        numberOfTurns = inductor.GetNumberOfTurns();
    }

    protected override GameObject CreateInstance(Transform componentsParent)
    {
        GameObject obj = CreateComponent<Inductor>(componentsParent);
        ResetComponent(obj);
        return obj;
    }

    protected override void ResetComponent(GameObject obj)
    {
        Inductor inductorComponent = obj.GetComponent<Inductor>();
        inductorComponent.LoadInductor(inductance, numberOfTurns);
    }
}