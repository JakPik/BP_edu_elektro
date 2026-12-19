/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: NodeDataModel
 */

/// <summary>
/// Stores electrical values passed between nodes in a circuit,
/// including voltage, current, resistance and signal type.
/// </summary>
public class NodeDataModel
{
    /// <summary>
    /// Type of electrical signal represented by this model.
    /// </summary>
    public SignalType signalType;

    /// <summary>
    /// Stored voltage value.
    /// </summary>
    public ComplexFloat Uc;

    /// <summary>
    /// Stored current value.
    /// </summary>
    public ComplexFloat Ic;

    /// <summary>
    /// Stored resistance value.
    /// </summary>
    public ComplexFloat Rc;

    /// <summary>
    /// Initializes the model with the specified electrical values and signal type.
    /// </summary>
    /// <param name="Uc">Initial voltage value.</param>
    /// <param name="Ic">Initial current value.</param>
    /// <param name="Rc">Initial resistance value.</param>
    /// <param name="signalType">Type of signal used in the circuit.</param>
    public NodeDataModel(ComplexFloat Uc, ComplexFloat Ic, ComplexFloat Rc, SignalType signalType)
    {
        this.Uc = Uc;
        this.Ic = Ic;
        this.Rc = Rc;

        this.signalType = signalType;
    }

    /// <summary>
    /// Subtracts the specified voltage and resistance from the stored values.
    /// </summary>
    /// <param name="U">Voltage to subtract.</param>
    /// <param name="R">Resistance to subtract.</param>
    public void UpdateReduceValues(ComplexFloat U, ComplexFloat R)
    {
        Uc -= U;
        Rc -= R;
    }

    /// <summary>
    /// Sets the stored electrical values to the specified values.
    /// </summary>
    /// <param name="Uc">New voltage value.</param>
    /// <param name="Ic">New current value.</param>
    /// <param name="Rc">New resistance value.</param>
    public void SetValues(ComplexFloat Uc, ComplexFloat Ic, ComplexFloat Rc)
    {
        this.Uc = Uc;
        this.Ic = Ic;
        this.Rc = Rc;
    }
}