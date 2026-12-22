/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Node_Branch
 */

using System;
using System.Collections.Generic;
using UnityEngine;

public class Node_Branch : Node
{
    #region Variables
    [SerializeField] private Node[] _nextBranchNode = new Node[3];
    [SerializeField] private ComplexFloat[] _branch_R = new ComplexFloat[3];
    [SerializeField] private bool[] _branchConnected = new bool[3];
    private BranchLightRenderer _branchLightrender;
    [SerializeField] private Dictionary<int,ComplexFloat> _validBranches;

    private bool _shortCircuited = false;
    #endregion

    #region Calculation
    /// <summary>
    /// Handles the calculation flow according to the node type:
    /// <list type="bullet">
    ///     <item>
    ///         <description>
    ///             <see cref="NodeType.BRANCH_OUT"/>: Calculates the local voltage and current,
    ///             then starts the calculation for each branch using the local values as
    ///             <paramref name="originValues"/>.
    ///         </description>
    ///     </item>
    ///     <item>
    ///         <description>
    ///             <see cref="NodeType.BRANCH_IN"/>: Does not perform a local calculation
    ///             and passes the calculation to the next node.
    ///         </description>
    ///     </item>
    /// </list>
    /// </summary>
    /// <inheritdoc/>
    public override void CalculateValues(NodeDataModel passValues, NodeDataModel originValues)
    {
        Logger.LogNode(this, _type.ToString(), LogType.INFO);
        if (_type == NodeType.BRANCH_OUT) BranchOutValueCalculation(passValues);

        if (_nextNode == null) return;

        _nextNode.CalculateValues(passValues, originValues);
    }

    private void BranchOutValueCalculation(NodeDataModel passValues)
    {
        ComplexFloat zeroRef = new ComplexFloat();
        ComplexFloat currentSplit = new ComplexFloat();
        ComplexFloat local_I;

        NodeDataModel localValues = new NodeDataModel(
            U,
            new ComplexFloat(),
            new ComplexFloat(),
            passValues.signalType);

        NodeDataModel staticValues = new NodeDataModel(
            U,
            new ComplexFloat(),
            new ComplexFloat(),
            passValues.signalType);

        (U, I) = NodeCalculationModel.CalculateNodeValues(passValues, R);

        if(_shortCircuited)
        {
            currentSplit = NodeCalculationModel.CalculateShortCircuitCurrentSplit(_branch_R, _branchConnected, I);
        }
        
        for (int i = 0; i < _nextBranchNode.Length; i++)
        {
            if(!_branchConnected[i]) continue;

            if(_shortCircuited)
            {
                local_I = (_branch_R[i].GetInfinite() || _branch_R[i].GetMagnitude() != 0)? zeroRef : currentSplit;
            }
            else
            {
                local_I = NodeCalculationModel.CalculateCurrentDivider(I, _branch_R, i, _validBranches);
            }
            
            localValues.SetValues(U, local_I, _branch_R[i]);
            staticValues.SetValues(U, local_I, R);
            _nextBranchNode[i].CalculateValues(localValues, staticValues);
        }
    }

    /// <summary>
    /// Calculates the resistance of this node and its branches, then adds the resistance
    /// sum returned by the subsequent node, if one exists.
    /// For <see cref="NodeType.BRANCH_OUT"/>, also identifies short circuits and calculates
    /// the resistance of individual branches.
    /// </summary>
    /// <inheritdoc/>
    public override ComplexFloat GetResistanceSum(SignalType signalType, float frequency)
    {
        _shortCircuited = false;
        if (_type == NodeType.BRANCH_OUT)
        {
            (_shortCircuited, R, _branch_R, _validBranches) = NodeCalculationModel.CalculateBranchResistance(_nextBranchNode, _branchConnected, signalType, frequency);
            Logger.LogNode(this, "Calculating Local Resistance\nLocal R: " + R, LogType.INFO);
        }

        return _nextNode == null? R: R + _nextNode.GetResistanceSum(signalType, frequency);
    }
    #endregion

    #region Node Conections

    /// <summary>
    /// Checks the connection state of this node and the subsequent nodes.
    /// For <see cref="NodeType.BRANCH_OUT"/>, also checks the branch connections.
    /// Updates the visual connection indicators according to the resulting states.
    /// </summary>
    /// <inheritdoc/>
    public override bool CheckConection()
    {
        if (_type == NodeType.BRANCH_OUT) _connected = CheckBranchOutConections();

        if(_nextNode == null)
        {
            _branchLightrender.SetBranchConectionLight(_branchConnected, _connected, _type);
            return _connected;
        }
        else
        {
            var nextConnected = _nextNode.CheckConection();
            if (_type == NodeType.BRANCH_OUT) _branchLightrender.SetBranchConectionLight(_branchConnected, null, NodeType.BRANCH_IN);
            if (_type == NodeType.BRANCH_IN) _connected = nextConnected;
            _branchLightrender.SetBranchConectionLight(_branchConnected, nextConnected ? _connected : nextConnected, _type);
            return nextConnected ? _connected : nextConnected;
        }
    }

    private bool CheckBranchOutConections()
    {
        int disconnectedBranches = 0;
        for (int i = 0; i < _nextBranchNode.Length; i++)
        {
            if (_nextBranchNode[i] != null)
            {
                _branchConnected[i] = _nextBranchNode[i].CheckConection();
                disconnectedBranches += _branchConnected[i] ? 0 : 1;
            }
            else
            {
                disconnectedBranches++;
            }
        }
        return !(disconnectedBranches == _branchConnected.Length);
    }
    #endregion

    #region Conection Construction

    /// <summary>
    /// Builds the connections for this node according to its type.
    /// For <see cref="NodeType.BRANCH_OUT"/>, builds the outgoing branch connections;
    /// otherwise, builds the incoming branch connection.
    /// Logs any exceptions that occur during the construction process.
    /// </summary>
    /// <inheritdoc/>
    public override void BuildConections(Node branchInRef, int branchId, string containerName)
    {
        try
        {
            if (_type == NodeType.BRANCH_OUT)
            {
                BuildBracnhOutConections(branchInRef, branchId, containerName);
            }
            else
            {
                BuildBranchInConection(branchInRef, branchId, containerName);
            }
        }
        catch (Exception e)
        {
            Logger.LogNode(this, e.Message, LogType.ERROR);
        }
    }

    private void BuildBracnhOutConections(Node branchInRef, int branchId, string containerName)
    {
        for (int i = 0; i < _nextBranchNode.Length; i++)
        {
            if (_nextBranchNode[i] != null)
            {
                LineRenderer.BuildLine(this, GetOutPortPosition(i), _nextBranchNode[i].GetInPortPosition(0), containerName, i);
                _nextBranchNode[i].BuildConections(_nextNode, i, containerName);
            }
            else
            {
                Logger.LogNode(this, "Branch " + i + " is empty", LogType.EXCEPTION);
            }
        }
        _nextNode.BuildConections(branchInRef, branchId, containerName);
    }

    private void BuildBranchInConection(Node branchInRef, int branchId, string containerName)
    {
        if(_nextNode == null)
        {
            LineRenderer.BuildLine(this, GetOutPortPosition(0), branchInRef.GetInPortPosition(branchId), containerName);
        }
        else
        {
            LineRenderer.BuildLine(this, GetOutPortPosition(0), _nextNode.GetInPortPosition(0), containerName);
            _nextNode.BuildConections(branchInRef, branchId, containerName);
        }
    }
    #endregion

    #region Node_Branch local logic

    /// <summary>
    /// Initializes the branch light renderer used to display connection states.
    /// </summary>
    /// <param name="branchLightRenderer">The renderer responsible for displaying branch connection states.</param>
    public void InitLightRenderer(BranchLightRenderer branchLightRenderer)
    {
        _branchLightrender = branchLightRenderer;
    }
    #endregion
}
