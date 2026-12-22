/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: CapacitorData
 */

using UnityEngine;

/// <summary>
/// Stores capacitor data, including its capacitance and charging resistance change.
/// </summary>
[System.Serializable]
public class CapacitorData : ComponentData
{
    [SerializeField] private float capacitance;

    /// <summary>
    /// Gets the resistance change associated with the capacitor's charging state.
    /// </summary>
    public ComplexFloat ChargingRezistanceChange {get; private set;}

    /// <summary>
    /// Gets the capacitance value of the capacitor.
    /// </summary>
    public float Capacitance => capacitance;

    /// <summary>
    /// Initializes capacitor data with the specified capacitance.
    /// </summary>
    /// <param name="capacitance">Capacitance value of the capacitor.</param>
    public CapacitorData(float capacitance)
    {
        this.capacitance = capacitance;
        ChargingRezistanceChange = new ComplexFloat();
        type = ComponentType.CAPACITOR;
    }

    /// <summary>
    /// Updates the resistance change associated with the capacitor's charging state.
    /// </summary>
    /// <param name="value">New resistance change value.</param>
    /// <param name="isInfinite">Indicates whether the resistance change should be marked as infinite.</param>
    public void UpdatChargingResistance(ComplexFloat value, bool isInfinite)
    {
        ChargingRezistanceChange = new ComplexFloat(value.real, value.imaginary, isInfinite);
    }
}