/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InfoWallPanel
 */

using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Displays configurable informational content, including text and an optional
/// image. Selects the content according to the current game difficulty and
/// adapts its appearance to the active VFX quality level.
/// </summary>
public class InfoWallPanel: VFXLevelEventHandler
{
    [SerializeField] private UIDocument _uiDocument;

    [SerializeField] private InfoPanelData _easyDifficultyData;
    [SerializeField] private InfoPanelData _normalDifficultyData;

    [SerializeField] private InfoPanelData _hardDifficultyData;

    private InfoPanelData _curData;

    private Image _image;
    private Label _labelTop;
    private Label _labelBottom;

    private VisualElement _hologramEffect;
    private VisualElement _panel;

    private void Awake() {
        _panel = _uiDocument.rootVisualElement.Q<VisualElement>("Display");
        _image = _uiDocument.rootVisualElement.Q<Image>("Image");
        _labelTop = _uiDocument.rootVisualElement.Q<Label>("Label_top");
        _labelBottom = _uiDocument.rootVisualElement.Q<Label>("Label_bottom");
        _hologramEffect = _uiDocument.rootVisualElement.Q<VisualElement>("HologramEffect");
    }

    private void Start() {
        UpdateUI();
    }

    /// <summary>
    /// Updates the bottom text of the panel and applies the specified style.
    /// Hides the label when the supplied text is empty.
    /// </summary>
    /// <param name="text">The text to display.</param>
    /// <param name="labelStyle">The visual style to apply to the label.</param>
    public void UpdateTextBottom(string text, LabelStyles labelStyle)
    {
        _curData.textBottom = text;
        _labelBottom.text = _curData.textBottom;
        if(_curData.textBottom == "")
        {
            _labelBottom.style.display = DisplayStyle.None;
        }
        else
        {
            UIStyleControler.StyleLabel(_labelBottom, labelStyle);
            _labelBottom.style.display = DisplayStyle.Flex;
        }
    }

    [ContextMenu("Update UI")]
    private void UpdateUI()
    {
        switch(PersistanceManager.GetLevelDifficulty())
        {
            case LevelDifficulty.EASY:
                _curData = _easyDifficultyData;
            break;
            case LevelDifficulty.NORMAL:
                _curData = _normalDifficultyData;
            break;
            case LevelDifficulty.HARD:
                _curData = _hardDifficultyData;
            break;
        }

        _labelBottom.text = _curData.textBottom;
        _labelTop.text = _curData.textTop;
        if(_curData.panelImage == null)
        {
            _image.style.display = DisplayStyle.None;
        }
        else
        {
            _image.image = _curData.panelImage;
        }
        if(_curData.textBottom == "")
        {
            _labelBottom.style.display = DisplayStyle.None;
        }
        else
        {
            UIStyleControler.StyleLabel(_labelBottom, _curData.bottomLabelStyle);
        }
        UIStyleControler.StyleLabel(_labelTop, _curData.topLabelStyle);
    }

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
}