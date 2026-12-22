/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Resistor
 */

using UnityEngine;

/// <summary>
/// Represents a resistor circuit component and manages its resistance data,
/// color code display, and interaction with connected circuit nodes.
/// </summary>
public class Resistor : CircuitComponent
{
    [SerializeField] private ResistorData resistorData;

    /// <summary>
    /// Gets the resistance value of the resistor.
    /// </summary>
    /// <returns>The resistor's resistance.</returns>
    public ComplexFloat GetResistorResistance() => resistorData.Resistance;

    private Renderer rend;
    private MaterialPropertyBlock propBlock;
    private bool _canShowData = true;

    /// <summary>
    /// Initializes the resistor with the specified resistance, updates its color code,
    /// saves its initial state, and configures its displayed properties
    /// according to the current level difficulty.
    /// </summary>
    /// <param name="resistance">Resistance value to assign to the resistor.</param>
    public void LoadResistor(ComplexFloat resistance)
    {
        resistorData = new ResistorData(resistance);
        SetColorCode();
        SaveCurrentState();
        LockGrab(false);
        if(PersistanceManager.GetLevelDifficulty() == LevelDifficulty.EASY) {
            ComponentPropertyData[] data =
            {
                new ComponentPropertyData
                {
                    label = "Odpor",
                    value = NodeCalculationModel.FormatValue(resistance, ElectricalQuantityType.RESISTANCE)
                }
            };
            _componentPropertyPanel.SetData(data, "Rezistor");
        }
        else
        {
            _canShowData = false;
        }
    }

    private void SetColorCode()
    {
        rend = GetComponent<Renderer>();
        propBlock = new MaterialPropertyBlock();
        Color[] colorCode = resistorData.ColorCode;
        propBlock.SetColor("_Color_1", colorCode[0]);
        propBlock.SetColor("_Color_2", colorCode[1]);
        propBlock.SetColor("_Color_3", colorCode[2]);
        propBlock.SetColor("_Color_4", colorCode[3]);
        propBlock.SetColor("_Color_5", colorCode[4]);
        rend.SetPropertyBlock(propBlock);
    }

    public override ComponentData GetComponentData() => resistorData;

    public override bool CanConnectToNode() => nodeInteraction?.CanConnect(resistorData.type) ?? false;

    public override bool CanInteract() => _canShowData;
}
