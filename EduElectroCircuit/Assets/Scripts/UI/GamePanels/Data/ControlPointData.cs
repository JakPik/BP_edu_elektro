/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ValidationNodeData
 */

/// <summary>
/// Stores validation data for an electrical circuit node,
/// including its lock state, resistance, and expected electrical value.
/// </summary>
public struct ValidationNodeData
{
    public bool locked;
    public ComplexFloat resistance;
    public ComplexFloat expectedValue;
    public ElectricalQuantityType expectedValueType;
}