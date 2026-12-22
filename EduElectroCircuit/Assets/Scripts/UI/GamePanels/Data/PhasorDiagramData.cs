/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: PhasorDiagramData
 */

/// <summary>
/// Stores the voltage and current data used to display a phasor diagram.
/// </summary>
public struct PhasorDiagramData
{
    /// <summary>
    /// The formatted voltage value.
    /// </summary>
    public string voltage;

    /// <summary>
    /// The formatted current value.
    /// </summary>
    public string current;

    /// <summary>
    /// The complex voltage value used for phasor calculations.
    /// </summary>
    public ComplexFloat voltageComplex;

    /// <summary>
    /// The complex current value used for phasor calculations.
    /// </summary>
    public ComplexFloat currentComplex;

    /// <summary>
    /// Determines whether the phasor diagram should be displayed.
    /// </summary>
    public bool visible;
}