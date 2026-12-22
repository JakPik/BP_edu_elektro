/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: MeterUIPanel
 */

using UnityEngine.UIElements;

/// <summary>
/// Displays measurement information, including the meter name,
/// signal type, and measured value.
/// </summary>
public class MeterUIPanel : UIPanel
{
    private Label _meterName;
    private Label _signalType;
    private Label _value;
    private VisualElement _hologramEffect;

    void Awake()
    {
        _hologramEffect = display.rootVisualElement.Q<VisualElement>("HologramEffect");

        _meterName = display.rootVisualElement.Q<Label>("MeterName");
        _signalType = display.rootVisualElement.Q<Label>("SignalType");
        _value = display.rootVisualElement.Q<Label>("Value");
    }

    public override bool SetData<T>(T data)
    {
        if (data is MeasurePointData measurePointData)
        {
            _meterName.text = measurePointData.name;
            _signalType.text = measurePointData.signal;
            _value.text = measurePointData.value;
            Logger.LogUI(this, "Data loaded. ", LogType.SUCCESS);
            return true;
        }
        Logger.LogUI(this, "Data could not be loaded. ", typeof(T) + " != MeasurePointData");
        return false;
    }

    protected override void SetHighVFX()
    {
        _hologramEffect.style.display = DisplayStyle.Flex;
    }

    protected override void SetLowVFX()
    {
        _hologramEffect.style.display = DisplayStyle.None;
    }
}