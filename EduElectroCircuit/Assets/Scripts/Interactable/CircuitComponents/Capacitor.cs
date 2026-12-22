/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Capacitor
 */

using System.Collections;
using UnityEngine;

/// <summary>
/// Represents a capacitor circuit component and manages its charging behavior,
/// capacitance data, and interaction with connected circuit nodes.
/// </summary>
public class Capacitor : CircuitComponent
{
    [SerializeField] private CapacitorData _capacitorData;

    private Coroutine _DC_CapacitorRoutine;
    private bool _capacitorChargingStarted;
    const float ChargingMultiplier = 8;

    /// <summary>
    /// Gets the capacitance value of the capacitor.
    /// </summary>
    /// <returns>The capacitor's capacitance.</returns>
    public float GetCapacitance() => _capacitorData.Capacitance;
    
    /// <summary>
    /// Initializes the capacitor with the specified capacitance, saves its initial state,
    /// and updates its displayed properties.
    /// </summary>
    /// <param name="capacitance">Capacitance value to assign to the capacitor.</param>
    public void LoadCapacitor(float capacitance)
    {
        _capacitorData = new CapacitorData(capacitance);
        SaveCurrentState();
        LockGrab(false);
        ComponentPropertyData[] data =
        {
            new ComponentPropertyData
            {
                label = "Kapacita",
                value = NodeCalculationModel.FormatValue(capacitance, ElectricalQuantityType.CAPACITANCE)
            }
        };
        _componentPropertyPanel.SetData(data, "Kondenzátor");
    }

    public override void SetData(ComponentControlState controlState, ComplexFloat voltage, ComplexFloat current, ComplexFloat R, bool isDC)
    {
        if(isDC && !_capacitorChargingStarted && controlState == ComponentControlState.ACTIVE)
        {
            _capacitorChargingStarted = true;
            _DC_CapacitorRoutine = StartCoroutine(StartCapacitorCharging());
        }
        if(controlState == ComponentControlState.INACTIVE)
        {
            if(_DC_CapacitorRoutine != null) StopCoroutine(_DC_CapacitorRoutine);
            _capacitorData.UpdatChargingResistance(new ComplexFloat(), false);
            _capacitorChargingStarted = false;
        }
    }
    private IEnumerator StartCapacitorCharging()
    {
        float elapsed = 0f;
        float capacitance = _capacitorData.Capacitance;
        float totalRezistance = 255;
        ComplexFloat R = new ComplexFloat();
        while(_capacitorData.ChargingRezistanceChange.GetMagnitude() < 100000)
        {
            yield return new WaitForSeconds(0.5f);
            elapsed += 0.5f;
            float divider = capacitance * totalRezistance * ChargingMultiplier;
            R.real += Mathf.Exp(elapsed/divider);
            _capacitorData.UpdatChargingResistance(R, false);
            SendData(nodeInteraction);
        }
        _capacitorData.UpdatChargingResistance(R, true);
        SendData(nodeInteraction);
        _DC_CapacitorRoutine = null;
    }

    public override ComponentData GetComponentData() => _capacitorData;

    public override bool CanConnectToNode() => nodeInteraction?.CanConnect(_capacitorData.type) ?? false;
}
