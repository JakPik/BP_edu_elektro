/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InductorData
 */

using UnityEngine;

/// <summary>
/// Stores inductor data, including its inductance and number of coil turns.
/// </summary>
[System.Serializable]
public class InductorData : ComponentData
{
    [SerializeField] private float inductance;
    [SerializeField] private int numberOfTurns;

    /// <summary>
    /// Gets the inductance value of the inductor.
    /// </summary>
    public float Inductance => inductance;

    /// <summary>
    /// Gets the number of turns in the inductor coil.
    /// </summary>
    public int NumberOfTurns => numberOfTurns;

    /// <summary>
    /// Initializes inductor data with the specified inductance and number of turns.
    /// </summary>
    /// <param name="inductance">Inductance value of the inductor.</param>
    /// <param name="numberOfTurns">Number of turns in the inductor coil.</param>
    public InductorData(float inductance, int numberOfTurns)
    {
        this.inductance = inductance;
        this.numberOfTurns = numberOfTurns;
        type = ComponentType.INDUCTOR;
    }
}