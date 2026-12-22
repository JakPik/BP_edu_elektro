/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DoorSignPanel
 */

using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Displays a configurable sign panel with a styled label and decorative frames.
/// Adapts its hologram appearance to the active VFX quality level.
/// </summary>
public class DoorSignPanel: VFXLevelEventHandler
{
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private string _labelText;
    [SerializeField] private LabelStyles _labelStyle;
    [SerializeField] private GameObject _frame_LD;
    [SerializeField] private GameObject _frame_RU;

    private Label _label;
    private VisualElement _panel;
    private VisualElement _hologramEffect;

    protected override void SetHighVFX()
    {
        _hologramEffect.style.display = DisplayStyle.Flex;
        SetPanelsAlpha(true, _panel);
    }

    protected override void SetLowVFX()
    {
        _hologramEffect.style.display = DisplayStyle.None;
        SetPanelsAlpha(false, _panel);
    }

    /// <summary>
    /// Initializes the panel, label, and hologram references, then applies
    /// the configured label text and style.
    /// </summary>
    private void Awake() {
        _panel = _uiDocument.rootVisualElement.Q<VisualElement>("Panel");
        _label = _uiDocument.rootVisualElement.Q<Label>("Label");
        _hologramEffect = _uiDocument.rootVisualElement.Q<VisualElement>("HologramEffect");
        _label.text = _labelText;
        UIStyleControler.StyleLabel(_label, _labelStyle);
    }

    /// <summary>
    /// Registers a callback that adjusts the decorative frame positions
    /// whenever the panel's dimensions change.
    /// </summary>
    private void Start() {
        _panel.RegisterCallback<GeometryChangedEvent>(_ => {
            float width = _panel.resolvedStyle.width;
           /* if(width > 160)
            {
                _label.style.whiteSpace = WhiteSpace.Normal;
            }*/
            Vector3 xOffset = new Vector3(width/200, 0,0);
            _frame_LD.transform.localPosition = _frame_LD.transform.localPosition + xOffset;
            _frame_RU.transform.localPosition = _frame_RU.transform.localPosition - xOffset;
        });
    }
}