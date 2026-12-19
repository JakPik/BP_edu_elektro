/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Node
 */

using System;
using UnityEngine;

/// <summary>
/// Defines the base class for circuit nodes, providing common data,
/// calculation methods, and connection functionality.
/// </summary>
public abstract class Node : MonoBehaviour
{
    #region  Variables
    [Header("Node Type")]
    [SerializeField] protected NodeType _type;

    [Header("Node Ports")]
    [Tooltip("Out port used for line generation")]
    [SerializeField] protected GameObject[] _outPort;
    [Tooltip("In port used for line generation")]
    [SerializeField] protected GameObject[] _inPort;

    [Header("Refferences")]
    [SerializeField] protected Node _nextNode;

    [Header("Control Variables")]
    [SerializeField] protected NodeCircuit_ID _nodeCircuit_ID;
    [Space(5)]
    [SerializeField] protected ComplexFloat R;
    [SerializeField] protected ComplexFloat U;
    [SerializeField] protected ComplexFloat I;
    [Space(5)]
    [SerializeField] protected bool _connected = false;
    [SerializeField] protected bool _locked = false;
    #endregion

    #region Calculation
    /// <summary>
    /// Calculates the voltage and current for this node.
    /// </summary>
    /// <param name="passValues">
    /// Data model containing values passed from the previous node.
    /// These values are updated according to this node's calculation logic.
    /// </param>
    /// <param name="originValues">
    /// Data model representing the values of the node from which this calculation originates.
    /// For linear connections, this is usually the source node; for branched connections,
    /// this contains the values of the node at the start of the branch.
    /// These values are not modified and serve as a reference for calculation purposes.
    /// </param>
    public abstract void CalculateValues(NodeDataModel passValues, NodeDataModel originValues);

    /// <summary>
    /// Calculates the equivalent resistance of this node and its connected components.
    /// </summary>
    /// <param name="signalType">Type of electrical signal used for the calculation.</param>
    /// <param name="frequency">Signal frequency in hertz.</param>
    /// <returns>
    /// The equivalent resistance of this node, added to the resistance sum received
    /// from the subsequent part of the circuit.
    /// </returns>
    public abstract ComplexFloat GetResistanceSum(SignalType signalType, float frequency);
    #endregion

    #region Node Conection
    /// <summary>
    /// Checks whether this node has a valid connection.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if the connection is valid; otherwise, <see langword="false"/>.
    /// </returns>
    public abstract bool CheckConection();
    #endregion

    #region Conection Construction
    /// <summary>
    /// Builds the connections associated with this node.
    /// </summary>
    /// <param name="branchInRef">Reference to the branch input node.</param>
    /// <param name="branchId">Identifier of the branch being constructed.</param>
    /// <param name="containerName">Name of the container used to organize the generated connections.</param>
    public abstract void BuildConections(Node branchInRef, int branchId, string containerName);
    #endregion

    #region Node local logic
    /// <summary>
    /// Gets the position and direction data of an output port.
    /// </summary>
    /// <param name="idx">Index of the output port.</param>
    /// <returns>Position and direction data of the specified output port.</returns>
    /// <exception cref="Exception">Thrown when the specified output port does not exist.</exception>
    protected PortData GetOutPortPosition(int idx)
    {
        if (idx < _outPort.Length)
        {
            return new PortData(transform.TransformDirection(_outPort[idx].transform.localPosition.normalized), _outPort[idx].transform.position, _outPort[idx].transform.localPosition);
        }
        throw new Exception("OutPort not found");
    }

    /// <summary>
    /// Gets the position and direction data of an input port.
    /// </summary>
    /// <param name="idx">Index of the input port.</param>
    /// <returns>Position and direction data of the specified input port.</returns>
    /// <exception cref="Exception">Thrown when the specified input port does not exist.</exception>
    public PortData GetInPortPosition(int idx)
    {
        if (idx < _inPort.Length)
        {
            return new PortData(transform.TransformDirection(_inPort[idx].transform.localPosition.normalized), _inPort[idx].transform.position, null);
        }
        throw new Exception("InPort not found");
    }

    /// <summary>
    /// Resets the voltage, current, and resistance values of this node.
    /// </summary>
    protected void RefreshValues()
    {
        U.Refresh();
        I.Refresh();
        R.Refresh();
    }

    /// <summary>
    /// Gets the type of this node.
    /// </summary>
    /// <returns>The node's type.</returns>
    public NodeType GetNodeType() => _type;
    #endregion
}
