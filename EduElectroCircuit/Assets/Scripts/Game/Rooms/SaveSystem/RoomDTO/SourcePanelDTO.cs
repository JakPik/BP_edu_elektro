/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: SourcePanelDTO
 */

using System;

[Serializable]
public class SourcePanelDTO
{
    public string sourceType;
    public string signalType;
    public ComplexFloat sourceValue;
    public float frequency = 0f;

    public SourcePanelDTO(Node_Source node)
    {
        SourceData sourceData = node.GetSourceData();
        sourceType = sourceData.sourceType.ToString();
        signalType = sourceData.signalType.ToString();
        sourceValue = sourceData.sourceValue;
        frequency = sourceData.frequency;
    }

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