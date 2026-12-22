/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: SourcePanelDTO
 */

using System;

/// <summary>
/// Stores source panel data in a serializable format for saving and loading source nodes.
/// </summary>
[Serializable]
public class SourcePanelDTO
{
    /// <summary>
    /// String representation of the source electrical quantity type.
    /// </summary>
    public string sourceType;

    /// <summary>
    /// String representation of the electrical signal type.
    /// </summary>
    public string signalType;

    /// <summary>
    /// Serialized source voltage or current value.
    /// </summary>
    public ComplexFloat sourceValue;

    /// <summary>
    /// Frequency of the source signal in hertz.
    /// </summary>
    public float frequency = 0f;

    /// <summary>
    /// Creates a serializable source panel data object from the specified source node.
    /// </summary>
    /// <param name="node">Source node data to serialize.</param>
    public SourcePanelDTO(Node_Source node)
    {
        SourceData sourceData = node.GetSourceData();
        sourceType = sourceData.sourceType.ToString();
        signalType = sourceData.signalType.ToString();
        sourceValue = sourceData.sourceValue;
        frequency = sourceData.frequency;
    }

    /// <summary>
    /// Converts the serialized source data and applies it to the specified source node.
    /// </summary>
    /// <param name="node_Source">Source node to update.</param>
    public void DTO_ToSourceNode(Node_Source node_Source)
    {
        node_Source.SetSourceData(new SourceData{
            sourceValue = sourceValue,
            sourceType = Enum.Parse<ElectricalQuantityType>(sourceType),
            signalType = Enum.Parse<SignalType>(signalType),
            frequency = frequency
        });
    }
}