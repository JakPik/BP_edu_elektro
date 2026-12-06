/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Node_Source
 */

using System;
using UnityEngine;

public class Node_Transformer : Node
{
    #region Variables
    [SerializeField] protected Node_Interactive _transformerIn;
    [SerializeField] protected Node_Interactive _transformerOut;

    private float _numberOfTurnsIn;
    private float _numberOfTurnsOut;

    #endregion

    private void Awake()
    {
        if (_transformerIn == null || _transformerOut == null) throw new Exception("Transformer not properly Initiated. Assign values to TransformerIn and TransformerOut");
    }

    #region Calculation
    /// <summary>
    /// Starts the calculation process.
    /// </summary>
    /// <inheritdoc />
    public override void CalculateValues(NodeDataModel passValues, NodeDataModel originValues)
    {
        if(!_connected) return;
        U = passValues.Uc;
        float ratio = _numberOfTurnsOut / _numberOfTurnsIn;
        ComplexFloat Uout = U * ratio;
        I = U / R;
        NodeDataModel outData = new NodeDataModel(Uout, I, R, passValues.signalType);
        NodeDataModel originData = new NodeDataModel(Uout, I, R, passValues.signalType);
        _transformerOut.CalculateValues(outData, originData);
    }

    public override ComplexFloat GetResistanceSum(SignalType _signalType, float _frequency)
    {
        ComponentData componentData = _transformerIn?.GetComponentData();
        if(componentData != null && componentData.type == ComponentType.INDUCTOR) _numberOfTurnsIn = ((InductorData)componentData).NumberOfTurns;

        componentData = _transformerOut?.GetComponentData();
        if(componentData != null && componentData.type == ComponentType.INDUCTOR) _numberOfTurnsOut = ((InductorData)componentData).NumberOfTurns;

        R = _transformerOut.GetResistanceSum(_signalType, _frequency);
        return new ComplexFloat();
    }
    #endregion

    #region Node Conection
    public override bool CheckConection()
    {
        _connected = _transformerOut.CheckConection();

        return true;
    }
    #endregion

    #region Conection Construction
    public override void BuildConections(Node branchInRef, int branchId, string containerName)
    {
        _transformerOut.BuildConections(null, branchId, containerName);
    }
    #endregion
}