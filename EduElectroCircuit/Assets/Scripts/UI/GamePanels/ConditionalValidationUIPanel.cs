/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ConditionalValidationUIPanel
 */

using UnityEngine.UIElements;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Displays the validation state of a node, including the status of its
/// individual conditions and whether the node is locked or unlocked.
/// Adapts the hologram appearance to the active VFX quality level.
/// </summary>
public class ConditionalValidationUIPanel : UIPanel
{
    [SerializeField] private string _lockedStateLabel;
    [SerializeField] private string _unlockedStateLabel;

    [SerializeField] private string _validConditionStatus;
    [SerializeField] private string _invalidConditionStatus;
    private Label _stateLabel;
    private Label _condition1Label;
    private Label _condition2Label;
    private Label _condition3Label;
    private Label _condition4Label;
    private VisualElement _hologramEffect;


    void Awake()
    {
        _hologramEffect = display.rootVisualElement.Q<VisualElement>("HologramEffect");
        _stateLabel = display.rootVisualElement.Q<Label>("State");
        VisualElement panel = display.rootVisualElement.Q<VisualElement>("Condition_1");
        _condition1Label = panel.Q<Label>("Status");
        panel = display.rootVisualElement.Q<VisualElement>("Condition_2");
        _condition2Label = panel.Q<Label>("Status");
        panel = display.rootVisualElement.Q<VisualElement>("Condition_3");
        _condition3Label = panel.Q<Label>("Status");
        panel = display.rootVisualElement.Q<VisualElement>("Condition_4");
        _condition4Label = panel.Q<Label>("Status");

        _stateLabel.text = _lockedStateLabel;
        UIStyleControler.StyleLabel(_stateLabel, LabelStyles.ERROR);

        _condition1Label.text = _invalidConditionStatus;
        UIStyleControler.StyleLabel(_condition1Label, LabelStyles.ERROR);
        _condition2Label.text = _invalidConditionStatus;
        UIStyleControler.StyleLabel(_condition2Label, LabelStyles.ERROR);
        _condition3Label.text = _invalidConditionStatus;
        UIStyleControler.StyleLabel(_condition3Label, LabelStyles.ERROR);
        _condition4Label.text = _invalidConditionStatus;
        UIStyleControler.StyleLabel(_condition4Label, LabelStyles.ERROR);
    }

    /// <summary>
    /// Updates the individual condition statuses and the overall node state
    /// using the supplied validation results.
    /// </summary>
    /// <inheritdoc/>
    public override bool SetData<T>(T data)
    {
        if (data is List<bool> nodeData)
        {
            _condition1Label.text = nodeData[0]? _validConditionStatus : _invalidConditionStatus;
            UIStyleControler.StyleLabel(_condition1Label, nodeData[0]? LabelStyles.SUCCESS : LabelStyles.ERROR);
            _condition2Label.text = nodeData[1]? _validConditionStatus : _invalidConditionStatus;
            UIStyleControler.StyleLabel(_condition2Label, nodeData[1]? LabelStyles.SUCCESS : LabelStyles.ERROR);
            _condition3Label.text = nodeData[2]? _validConditionStatus : _invalidConditionStatus;
            UIStyleControler.StyleLabel(_condition3Label, nodeData[2]? LabelStyles.SUCCESS : LabelStyles.ERROR);
            _condition4Label.text =nodeData[3]? _validConditionStatus : _invalidConditionStatus;
            UIStyleControler.StyleLabel(_condition4Label, nodeData[3]? LabelStyles.SUCCESS : LabelStyles.ERROR);

            bool locked = nodeData.Contains(false);
            _stateLabel.text = locked? _lockedStateLabel : _unlockedStateLabel;
            UIStyleControler.StyleLabel(_stateLabel, locked? LabelStyles.ERROR : LabelStyles.SUCCESS);
            return true;
        }
        Logger.LogUI(this, "Data could not be loaded. ", typeof(T) + " != ControlPointData");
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