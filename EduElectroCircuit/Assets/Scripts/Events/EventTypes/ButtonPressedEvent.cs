/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ButtonPressedEvent
 */

/// <summary>
/// Represents an event triggered when a button changes its pressed state.
/// </summary>
public class ButtonPressedEvent : EventBaseType
{
    /// <summary>
    /// Indicates whether the button is currently on.
    /// </summary>
    public bool IsON;

    /// <summary>
    /// Initializes a new button pressed event with the specified state.
    /// </summary>
    /// <param name="isON">Indicates whether the button is on.</param>
    public ButtonPressedEvent(bool isON)
    {
        IsON = isON;
    }

    /// <summary>
    /// Returns a string representation of the button's current state.
    /// </summary>
    /// <returns>A string containing the button's on/off state.</returns>
    public override string DisplayData()
    {
        return "(Is ON: " + IsON.ToString() + ")";
    }
}