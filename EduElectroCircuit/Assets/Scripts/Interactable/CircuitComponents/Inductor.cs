/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Inductor
 */

using UnityEngine;

/// <summary>
/// Represents an inductor circuit component and manages its inductance data
/// and interaction with connected circuit nodes.
/// </summary>
public class Inductor : CircuitComponent
{
    [SerializeField] private InductorData _inductorData;

    /// <summary>
    /// Gets the inductance value of the inductor.
    /// </summary>
    /// <returns>The inductor's inductance.</returns>
    public float GetInductance() => _inductorData.Inductance;

    /// <summary>
    /// Gets the number of turns in the inductor coil.
    /// </summary>
    /// <returns>The number of turns in the coil.</returns>
    public int GetNumberOfTurns() => _inductorData.NumberOfTurns;
    
    /// <summary>
    /// Initializes the inductor with the specified inductance and number of turns,
    /// saves its initial state, and updates its displayed properties.
    /// </summary>
    /// <param name="inductance">Inductance value to assign to the inductor.</param>
    /// <param name="numberOfTurns">Number of turns in the inductor coil.</param>
    public void LoadInductor(float inductance, int numberOfTurns)
    {
        _inductorData = new InductorData(inductance, numberOfTurns);
        SaveCurrentState();
        LockGrab(false);
        ComponentPropertyData[] data =
        {
            new ComponentPropertyData
            {
                label = "Indukčnost",
                value = NodeCalculationModel.FormatValue(inductance, ElectricalQuantityType.INDUCTANCE)
            },
            new ComponentPropertyData
            {
                label = "Počet závitů",
                value = numberOfTurns.ToString()
            }
        };
        _componentPropertyPanel.SetData(data, "Cívka");
    }

    public override void SetData(ComponentControlState controlState, ComplexFloat voltage, ComplexFloat current, ComplexFloat R, bool isDC)
    {
        if(!isDC && controlState == ComponentControlState.ACTIVE)
        {
            // magnetic field not implemented
        }
    }

    public override ComponentData GetComponentData() => _inductorData;

    public override bool CanConnectToNode() => nodeInteraction?.CanConnect(_inductorData.type) ?? false;
}
