/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ControlPointUIPanel
 */

using UnityEngine.UIElements;
using UnityEngine;
using System;

/// <summary>
/// Displays validation information for a control point, including its
/// resistance, required value, and locked or unlocked state.
/// Selects the panel layout and labels based on the configured validation type.
/// </summary>
public class ControlPointUIPanel : UIPanel
{
    [SerializeField] private ValidationPanelType _validationType;
    [SerializeField] private VisualTreeAsset _doorValidation;
    [SerializeField] private VisualTreeAsset _sourceValidation;
    [SerializeField] private VisualTreeAsset _generatorValidation;

    [SerializeField] private ValidationTypeLabels _doorValidationLabels;
    [SerializeField] private ValidationTypeLabels _sourceValidationLabels;
    [SerializeField] private ValidationTypeLabels _generatorValidationLabels;

    private string _lockedStateLabel;
    private string _unlockedStateLabel;
    private Label _stateLabel;
    private Label _resistanceLabel;
    private Label _requireLabel;
    private VisualElement _hologramEffect;

    void Awake()
    {
        switch(_validationType)
        {
            case ValidationPanelType.DOOR_VALIDATION:
                display.visualTreeAsset = _doorValidation;
                _lockedStateLabel = _doorValidationLabels.lockedStateLabel;
                _unlockedStateLabel = _doorValidationLabels.unlockedStateLabel;
            break;
            case ValidationPanelType.SOURCE_VALIDATION:
                display.visualTreeAsset = _sourceValidation;
                _lockedStateLabel = _sourceValidationLabels.lockedStateLabel;
                _unlockedStateLabel = _sourceValidationLabels.unlockedStateLabel;
            break;
            case ValidationPanelType.GENERATOR_VALIDATION:
                display.visualTreeAsset = _generatorValidation;
                _lockedStateLabel = _generatorValidationLabels.lockedStateLabel;
                _unlockedStateLabel = _generatorValidationLabels.unlockedStateLabel;
            break;
            default:
                throw new NotImplementedException("For validation type: " + _validationType.ToString() + ". No logic has been implemented!");
        }
        
        _hologramEffect = display.rootVisualElement.Q<VisualElement>("HologramEffect");
        _stateLabel = display.rootVisualElement.Q<Label>("State");
        _resistanceLabel = display.rootVisualElement.Q<Label>("Resistance");
        _requireLabel = display.rootVisualElement.Q<Label>("Required");

        _stateLabel.text = _lockedStateLabel;
        UIStyleControler.StyleLabel(_stateLabel, LabelStyles.ERROR);
        UIStyleControler.StyleLabel(_requireLabel, LabelStyles.ERROR);
    }

    public override bool SetData<T>(T data)
    {
        if (data is ValidationNodeData nodeData)
        {
            _resistanceLabel.text = NodeCalculationModel.FormatValue(nodeData.resistance, ElectricalQuantityType.RESISTANCE);
            _requireLabel.text = NodeCalculationModel.FormatValue(nodeData.expectedValue, nodeData.expectedValueType);
            DisplayLockState(nodeData.locked);
            Logger.LogUI(this, "Data loaded. ", LogType.SUCCESS);
            return true;
        }
        Logger.LogUI(this, "Data could not be loaded. ", typeof(T) + " != ControlPointData");
        return false;
    }

    /// <summary>
    /// Updates the displayed lock state and applies the corresponding
    /// visual styles to the state and required-value labels.
    /// </summary>
    /// <param name="locked">Whether the control point is currently locked.</param>
    private void DisplayLockState(bool locked)
    {
        if (locked)
        {
            _stateLabel.text = _lockedStateLabel;
            UIStyleControler.StyleLabel(_stateLabel, LabelStyles.ERROR);
            UIStyleControler.StyleLabel(_requireLabel, LabelStyles.ERROR);
        }
        else
        {
            _stateLabel.text = _unlockedStateLabel;
            UIStyleControler.StyleLabel(_stateLabel, LabelStyles.SUCCESS);
            UIStyleControler.StyleLabel(_requireLabel, LabelStyles.SUCCESS);
        }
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