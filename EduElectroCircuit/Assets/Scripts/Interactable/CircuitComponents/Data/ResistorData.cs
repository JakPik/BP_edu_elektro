/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ResistorData
 */

using UnityEngine;

/// <summary>
/// Stores resistor data, including its resistance and corresponding color code.
/// </summary>
[System.Serializable]
public class ResistorData : ComponentData
{
    [SerializeField] private ComplexFloat resistance;
    [SerializeField] private Color[] colorCode = new Color[5];

    /// <summary>
    /// Gets the resistance value of the resistor.
    /// </summary>
    public ComplexFloat Resistance => resistance;

    /// <summary>
    /// Gets the colors representing the resistor's resistance value.
    /// </summary>
    public Color[] ColorCode => colorCode;

    /// <summary>
    /// Initializes resistor data with the specified resistance and calculates its color code.
    /// </summary>
    /// <param name="resistance">Resistance value of the resistor.</param>
    public ResistorData(ComplexFloat resistance)
    {
        this.resistance = resistance;
        CalculateColorCode();
        type = ComponentType.RESISTOR;
    }

    private void CalculateColorCode()
    {
        int multiplier = 0;
        float R = resistance.real;
        while (R >= 1000)
        {
            R /= 10;
            multiplier++;
        }
        int firstDigit = (int)R / 100;
        int secondDigit = ((int)R / 10) - 10 * firstDigit;
        int thirdDigit = (int)(R - 100 * firstDigit - 10 * secondDigit);

        colorCode[0] = GetColor(firstDigit);
        colorCode[1] = GetColor(secondDigit);
        colorCode[2] = GetColor(thirdDigit);
        colorCode[3] = GetColor(multiplier);
        colorCode[4] = Color.black;
    }

    private Color GetColor(int digit)
    {
        return digit switch
        {
            0 => Color.black,
            1 => new Color(0.59f, 0.35f, 0.21f), // brown
            2 => Color.red,
            3 => new Color(0.8f, 0.36f, 0.06f), // orange
            4 => Color.yellow,
            5 => Color.green,
            6 => Color.blue,
            7 => new Color(0.91f, 0.11f, 0.91f), // violet
            8 => Color.gray,
            9 => Color.white,
            _ => throw new System.ArgumentException("Invalid digit for color code")
        };
    }
}