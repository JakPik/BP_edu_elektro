/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorPanelDTO
 */

using System;

/// <summary>
/// Stores validation panel data in a serializable format for saving and loading validation nodes.
/// </summary>
[Serializable]
public class DoorPanelDTO
{
    /// <summary>
    /// String representation of the expected electrical quantity type.
    /// </summary>
    public string expectedValueType;

    /// <summary>
    /// Expected value used for node validation.
    /// </summary>
    public ComplexFloat expectedValue;

    /// <summary>
    /// Resistance value of the validation node.
    /// </summary>
    public ComplexFloat resistance;

    /// <summary>
    /// Creates a serializable validation panel data object from the specified validation node.
    /// </summary>
    /// <param name="node">Validation node data to serialize.</param>
    public DoorPanelDTO(Node_Validation node)
    {
        ValidationNodeData nodeData = node.GetValidationNodeData();
        expectedValueType = nodeData.expectedValueType.ToString();
        expectedValue = nodeData.expectedValue;
        resistance = nodeData.resistance;
    }

    /// <summary>
    /// Converts the serialized validation data and applies it to the specified validation node.
    /// </summary>
    /// <param name="node_Validation">Validation node to update.</param>
    public void DTO_ToValidationNode(Node_Validation node_Validation)
    {
        node_Validation.SetValidationNodeData(new ValidationNodeData
        {
            locked = true,
            resistance = resistance,
            expectedValue = expectedValue,
            expectedValueType = Enum.Parse<ElectricalQuantityType>(expectedValueType)
        });
    }
}