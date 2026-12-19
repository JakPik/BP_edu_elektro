/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Node_Source
 */

using System;
using UnityEngine;

public class Node_Source : Node
{
    #region Variables
    [SerializeField] private ElectricalQuantityType _sourceType;
    [SerializeField] private SignalType _signalType;
    [SerializeField] private float _frequency;
    [SerializeField] private SourceUIPanel _uiPanel;

    [Header("Raised Events")]
    [SerializeField] private GenericEventChannel<CircuitActiveStateEvent> _circuitActiveStateEventChannel;

    [Header("Event Channels")]
    [SerializeField] private GenericEventChannel<NodeStateChange> _nodeStateChangeChannel;

    [Header("Audio refferences")]
    [SerializeField] protected AudioPlayer _audioPlayer;
    [SerializeField] protected string _powerOnKey;
    [SerializeField] protected string _powerOffKey;


    #endregion

    void Start()
    {
        _uiPanel.SetData(GetSourceData());
        CheckConection();
    }

    #region Calculation
    public override void CalculateValues(NodeDataModel passValues, NodeDataModel originValues)
    {
        if (_nextNode == null) return;
        _nextNode.CalculateValues(passValues, originValues);
    }

    public override ComplexFloat GetResistanceSum(SignalType _signalType, float _frequency)
    {
        Logger.LogNode(this, "Start calculating total Resistance", LogType.SUCCESS);
        
        if (_nextNode == null) return new ComplexFloat();

        R = _nextNode.GetResistanceSum(_signalType, _frequency);
        Logger.LogNode(this, "Total R: " + R, LogType.INFO);
        return R;
    }
    #endregion

    #region Node Conection
    public override bool CheckConection()
    {
        Logger.LogNode(this, "Checking Circuit conection state", LogType.SUCCESS);
        _connected = _nextNode.CheckConection();
        if (!_connected)
        {
            Logger.LogNode(this, "Circuit is disconnected", LogType.WARNING);
        }
        else
        {
            Logger.LogNode(this, "Circuit is connected", LogType.SUCCESS);
        }
        return _connected;
    }
    #endregion

    #region Conection Construction
    public override void BuildConections(Node branchInRef, int branchId, string containerName)
    {
        try
        {
            LineRenderer.BuildLine(this, GetOutPortPosition(0), _nextNode.GetInPortPosition(branchId), containerName);
        }
        catch (Exception e)
        {
            Logger.LogNode(this, e.Message, LogType.ERROR);
            return;
        }
        _nextNode.BuildConections(null, branchId, containerName);
    }
    #endregion
 
    #region Node_Source Get/Set data

    /// <summary>
    /// Creates and returns a data object containing this source node's settings and source value.
    /// </summary>
    /// <returns>
    /// A <see cref="SourceData"/> object containing the source value, quantity type,
    /// signal type, and frequency. The source value is taken from the node's voltage
    /// or current, depending on the selected source type.
    /// </returns>
    public SourceData GetSourceData()
    {
        ComplexFloat value;
        switch (_sourceType)
        {
            case ElectricalQuantityType.VOLTAGE: value = U; break;
            case ElectricalQuantityType.CURRENT: value = I; break;
            default: value = new ComplexFloat(); break;
        }
        return new SourceData
        {
            sourceValue = value,
            sourceType = _sourceType,
            signalType = _signalType,
            frequency = _frequency
        };
    }

    /// <summary>
    /// Applies the supplied source settings to this node and updates its UI panel.
    /// </summary>
    /// <param name="sourceData">
    /// Source data containing the source value, quantity type, signal type, and frequency.
    /// </param>
    /// <exception cref="Exception">
    /// Thrown when the specified source type is neither voltage nor current.
    /// </exception>
    public void SetSourceData(SourceData sourceData)
    {
        _sourceType = sourceData.sourceType;
        _signalType = sourceData.signalType;
        _frequency = sourceData.frequency;
        switch(_sourceType)
        {
            case ElectricalQuantityType.VOLTAGE:
                U = sourceData.sourceValue;
                break;
            case ElectricalQuantityType.CURRENT:
                I = sourceData.sourceValue;
                break;
            default:
                Logger.Log(this, "Source Node", _sourceType.ToString() + " is not a valid Source type", LogType.EXCEPTION);
                throw new Exception();
        }
        _uiPanel.SetData(sourceData);
    }
    #endregion

    #region Event Handling Logic
    private void OnEnable()
    {
        _nodeStateChangeChannel.OnEventRaised += GetConectionState;
    }

    private void OnDisable()
    {
        _nodeStateChangeChannel.OnEventRaised -= GetConectionState;
    }

    private void GetConectionState(NodeStateChange @event)
    {
        if(_nodeCircuit_ID != @event.nodeCircuit_ID) return;
        if(!@event.valueUpdate) {
            _uiPanel.TurnCircuitOff();
            _circuitActiveStateEventChannel.RaiseEvent(new CircuitActiveStateEvent(false, _nodeCircuit_ID), this.name);
            CheckConection();
        }
        else
        {
            CheckConection();
            if(_locked)
            {
                Calculate(_locked);
            }
        }
    }

    /// <summary>
    /// Activates or deactivates the circuit and, when activated, calculates the electrical
    /// values of the circuit starting from this source node.
    /// </summary>
    /// <param name="isOn">
    /// Indicates whether the circuit should be active. When activated, the calculation
    /// is performed only if the circuit is connected.
    /// </param>
    public void Calculate(bool isOn)
    {
        if(_locked != isOn) 
        {
            _circuitActiveStateEventChannel.RaiseEvent(new CircuitActiveStateEvent(isOn, _nodeCircuit_ID), this.name);
            _audioPlayer.PlaySound(isOn? _powerOnKey : _powerOffKey);
        }
        _locked = isOn;
        if (!isOn) return;
        if (!_connected)
        {
            Logger.LogNode(this, "Circuit not connected", LogType.WARNING);
            return;
        }

        Logger.LogNode(this, "Start circuit Calculation", LogType.SUCCESS);
        GetResistanceSum(_signalType, _frequency);
        switch(_sourceType)
        {
            case ElectricalQuantityType.VOLTAGE:
                I = U / R;
                break;
            case ElectricalQuantityType.CURRENT:
                U = R * I;
                break;
            default:
                Logger.Log(this, "Source Node", _sourceType.ToString() + " is not a valid Source type", LogType.EXCEPTION);
                throw new Exception();
        }

        NodeDataModel outData = new NodeDataModel(U, I, R, _signalType);
        NodeDataModel originData = new NodeDataModel(U, I, R, _signalType);
        CalculateValues(outData, originData);

        Logger.LogNode(this, "U: " + U + "V, I: " + I + " mA, R: " + R, LogType.INFO);
        Logger.LogNode(this, "Calculation completed", LogType.SUCCESS);
    }
    #endregion

    #region Debug Inspector Call Functions

    [ContextMenu("Construct line")]
    private void BuildLines()
    {
        string containerName = this.transform.parent.transform.parent.name;
        BuildConections(null, 0, containerName);
    }

    [ContextMenu("Test Calculation")]
    private void TestCalculation()
    {
        GetResistanceSum(_signalType, _frequency);
        Calculate(true);
    }
    #endregion
}