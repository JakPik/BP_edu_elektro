/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ComponentPropertyBlock
 */

using UnityEngine.UIElements;

/// <summary>
/// Stores references to the UI elements representing a component property,
/// including its container, label, and displayed value.
/// </summary>
public struct ComponentPropertyBlock
{
    public VisualElement _block;
    public Label _label;
    public Label _value;
}