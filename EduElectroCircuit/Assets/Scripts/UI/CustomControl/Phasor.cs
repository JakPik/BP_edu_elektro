/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Phasor
 */

using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Defines the visual properties and position of an individual phasor.
/// </summary>
[UxmlObject]
public partial class Phasor
{
    /// <summary>
    /// Gets or sets the phasor's display color.
    /// </summary>
    [UxmlAttribute]
    public Color phasorColor;

    /// <summary>
    /// Gets or sets the phasor's position in the radial viewer.
    /// </summary>
    [UxmlAttribute]
    public Vector2 phasorPosition;
}