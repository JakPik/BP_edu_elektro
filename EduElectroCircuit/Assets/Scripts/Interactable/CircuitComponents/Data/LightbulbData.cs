/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LightbulbData
 */

using System;
using UnityEngine;

/// <summary>
/// Stores lightbulb data, including its resistance, rated voltage, and maximum voltage.
/// </summary>
[Serializable]
public class LightbulbData : ComponentData
{
    [SerializeField] private ComplexFloat resistance;
    [SerializeField] private ComplexFloat ratedVoltage;
    [SerializeField] private ComplexFloat maxVoltage;

    /// <summary>
    /// Gets the resistance value of the lightbulb.
    /// </summary>
    public ComplexFloat Resistance => resistance;

    /// <summary>
    /// Gets the rated operating voltage of the lightbulb.
    /// </summary>
    public ComplexFloat RatedVoltage => ratedVoltage;

    /// <summary>
    /// Gets the maximum voltage the lightbulb can withstand.
    /// </summary>
    public ComplexFloat MaxVoltage => maxVoltage;

    /// <summary>
    /// Initializes lightbulb data with the specified resistance and voltage ratings.
    /// </summary>
    /// <param name="resistance">Resistance value of the lightbulb.</param>
    /// <param name="ratedVoltage">Rated operating voltage of the lightbulb.</param>
    /// <param name="maxVoltage">Maximum voltage the lightbulb can withstand.</param>
    public LightbulbData(ComplexFloat resistance, ComplexFloat ratedVoltage, ComplexFloat maxVoltage)
    {
        this.resistance = resistance;
        this.ratedVoltage = ratedVoltage;
        this.maxVoltage = maxVoltage;
    }

    /// <summary>
    /// Determines the lightbulb's state and brightness based on the supplied voltage.
    /// </summary>
    /// <param name="voltage">Voltage currently applied to the lightbulb.</param>
    /// <returns>
    /// A tuple containing the resulting <see cref="ComponentControlState"/> and
    /// brightness value. The state is <see cref="ComponentControlState.BROKEN"/>
    /// if the applied voltage exceeds the maximum voltage; otherwise, the brightness
    /// is calculated from the ratio of applied voltage to rated voltage.
    /// </returns>
    public (ComponentControlState, float) GetBrightness(ComplexFloat voltage)
    {
        if(voltage.GetMagnitude() > maxVoltage.GetMagnitude()) return (ComponentControlState.BROKEN, 0);
        float voltageRatio = voltage.GetMagnitude() / ratedVoltage.GetMagnitude();
        return (ComponentControlState.UNCHANGED, voltageRatio > 0 ? (float)Math.Pow(voltageRatio, 3) : 0.0f);
    }
}