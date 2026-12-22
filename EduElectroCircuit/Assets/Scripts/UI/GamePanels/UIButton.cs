/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: UIButton
 */

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

/// <summary>
/// Manages the state, appearance, and interaction of a UI Toolkit button,
/// including optional toggle behavior, enable state, and save/reset functionality.
/// </summary>
[System.Serializable]
public class UIButton
{
    [SerializeField] private string _buttonName;
    private Button _button;
    [SerializeField] private bool _isEnabled = true;
    public bool _toggleOn {get; private set; }
    [SerializeField] private string _toggleOnText;
    [SerializeField] private string _toggleOffText;
    [SerializeField] private UnityEvent<bool> _onInteraction;
    private bool _defaultEnable;
    private bool _defaultToogle;
    private bool _savedToggle;

    private const string StyleToggleON = "button-on";
    private const string StyleToggleOFF = "button-off";
    private const string StyleButtonClick = "active";
    private const string StyleButtonHover = "hover";
    private const float ClickTransition = 0.2f;

    /// <summary>
    /// Finds and initializes the button in the specified UI document,
    /// applies its initial toggle appearance, and sets its enabled state.
    /// </summary>
    /// <param name="display">The UI document containing the button.</param>
    /// <param name="isEnabled">Optional enabled-state override.</param>
    public void SetUpButton(UIDocument display, bool? isEnabled = null)
    {
        _button = display.rootVisualElement.Q<Button>(_buttonName);
        _defaultEnable = _isEnabled;
        _defaultToogle = _toggleOn;
        _button.RemoveFromClassList(_toggleOn? StyleToggleOFF: StyleToggleON);
        _button.AddToClassList(_toggleOn? StyleToggleON: StyleToggleOFF);
        _button.text = _toggleOn? _toggleOnText: _toggleOffText;
        
        ChangeButtonEnableState(_isEnabled);
    }

    /// <summary>
    /// Updates the button's hover visual state.
    /// </summary>
    /// <param name="hover">Whether the pointer is currently hovering over the button.</param>
    public void Hover(bool hover)
    {
        if(hover)
        {
            _button.AddToClassList(StyleButtonHover);
        }
        else
        {
            _button.RemoveFromClassList(StyleButtonHover);
            
        }
    }

    /// <summary>
    /// Restores the button's default toggle and enabled states,
    /// invokes its interaction event, and plays the click animation.
    /// </summary>
    /// <param name="coroutineOwner">The MonoBehaviour used to run the click animation.</param>
    public void OnButtonReset(MonoBehaviour coroutineOwner)
    {
        _toggleOn = _defaultToogle;
        _savedToggle = _defaultToogle;
        _isEnabled = _defaultEnable;
        ChangeButtonEnableState(_isEnabled);
        _onInteraction.Invoke(_toggleOn);
        coroutineOwner.StartCoroutine(ButtonClick());
    }

    /// <summary>
    /// Restores the last saved toggle state and the default enabled state,
    /// invokes the interaction event, and plays the click animation.
    /// </summary>
    /// <param name="coroutineOwner">The MonoBehaviour used to run the click animation.</param>
    public void OnButtonReload(MonoBehaviour coroutineOwner)
    {
        _toggleOn = _savedToggle;
        _isEnabled = _defaultEnable;
        ChangeButtonEnableState(_isEnabled);
        _onInteraction.Invoke(_toggleOn);
        coroutineOwner.StartCoroutine(ButtonClick());
    }

    /// <summary>
    /// Saves the current toggle state for later restoration with <see cref="OnButtonReload"/>.
    /// </summary>
    public void OnButtonStateSave()
    {
        _savedToggle = _toggleOn;
    }

    /// <summary>
    /// Sets the toggle state and immediately updates the button's appearance
    /// without invoking the interaction event.
    /// </summary>
    /// <param name="toggleOn">The toggle state to apply.</param>
    public void ButtonStateUpdate(bool toggleOn)
    {
        _toggleOn = toggleOn;
        StyleButton();
    }

    /// <summary>
    /// Toggles the button state, invokes the interaction event with the new state,
    /// and plays the click animation.
    /// </summary>
    /// <param name="coroutineOwner">The MonoBehaviour used to run the click animation.</param>
    public void ButtonInteraction(MonoBehaviour coroutineOwner)
    {
        _toggleOn = !_toggleOn;
        _onInteraction.Invoke(_toggleOn);
        coroutineOwner.StartCoroutine(ButtonClick());
    }

    /// <summary>
    /// Plays the button click animation and then refreshes its toggle appearance.
    /// </summary>
    public IEnumerator ButtonClick()
    {
        _button.AddToClassList(StyleButtonClick);
        yield return new WaitForSeconds(ClickTransition);
        _button.RemoveFromClassList(StyleButtonClick);

        StyleButton();
    }

    private void StyleButton()
    {
        _button.RemoveFromClassList(_toggleOn? StyleToggleOFF: StyleToggleON);
        _button.AddToClassList(_toggleOn? StyleToggleON: StyleToggleOFF);
        _button.text = _toggleOn? _toggleOnText: _toggleOffText;
    }

    /// <summary>
    /// Checks whether a position, converted to panel coordinates, falls within
    /// the button's world bounds. Disabled buttons are treated as non-interactable.
    /// </summary>
    /// <param name="position">The position to test.</param>
    /// <param name="worldToPanel">Scale factors used to convert the button bounds.</param>
    /// <returns>True if the position is inside the enabled button's bounds.</returns>
    public bool CheckBounds(Vector2 position, Vector2 worldToPanel)
    {
        if(!_isEnabled) return false;
        Rect rect = _button.worldBound;

        float x = rect.x * worldToPanel.x;
        float y = rect.y * worldToPanel.y;
        float width = rect.width * worldToPanel.x;
        float height = rect.height * worldToPanel.y;

        if(position.y < y || position.y > y + height) return false;
        if(position.x < x || position.x > x + width) return false;
        return true;
    }

    /// <summary>
    /// Enables or disables the button, updates its visibility,
    /// and stores the resulting state as the default enabled state.
    /// </summary>
    /// <param name="enabled">Whether the button should be enabled and visible.</param>
    public void ChangeButtonEnableState(bool enabled)
    {
        _button.SetEnabled(enabled);
        _defaultEnable = enabled;
        _isEnabled = enabled;
        _button.style.display = enabled? DisplayStyle.Flex : DisplayStyle.None;
    }
}