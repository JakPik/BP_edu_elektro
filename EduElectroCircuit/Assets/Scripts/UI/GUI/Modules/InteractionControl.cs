/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: InteractionControl
 */

using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using System;

/// <summary>
/// Manages the player's interaction, grab, and reload UI panels,
/// including their visibility transitions and reload progress indicator.
/// </summary>
public class InteractionControl
{
    private GameUIControl _gameUIControl;
    private VisualElement _playerGUI;

    private VisualElement _interactionContainer;
    private VisualElement _interactPanel;
    private Label _interactLabel;
    private VisualElement _grabPanel;
    private Label _grabLabel;
    private VisualElement _reloadPanel;
    private VisualElement _reloadPanelAnimation;

    private Label _reloadLabel;

    private Coroutine _interactCoroutine;
    private Coroutine _grabCoroutine;
    private Coroutine _reloadCoroutine;
    private Coroutine _reloadAnimationCoroutine;

    private bool _interactVisible = false;
    private bool _grabVisible = false;
    private bool _reloadVisible = false;

    /// <summary>
    /// Initializes the interaction UI by retrieving its visual elements,
    /// hiding the panels, and starting their initial hide animations.
    /// </summary>
    /// <param name="playerGUI">The root visual element containing the player UI.</param>
    /// <param name="gameUIControl">The UI controller used to manage animation coroutines.</param>
    public InteractionControl(VisualElement playerGUI, GameUIControl gameUIControl)
    {
        _gameUIControl = gameUIControl;
        _playerGUI = playerGUI;

        _interactionContainer = _playerGUI.Q<VisualElement>("InteractionContainer");

        _interactPanel = _playerGUI.Q<VisualElement>("InteractPanel");
        _grabPanel = _playerGUI.Q<VisualElement>("GrabPanel");
        _reloadPanel = _playerGUI.Q<VisualElement>("ReloadPanel");

        _reloadPanelAnimation = _reloadPanel.Q<VisualElement>("Animation");

        _interactLabel = _interactPanel.Q<Label>("Label");
        _grabLabel = _grabPanel.Q<Label>("Label");
        _reloadLabel = _reloadPanel.Q<Label>("Label");

        _interactPanel.style.display = DisplayStyle.None;
        _grabPanel.style.display = DisplayStyle.None;
        _reloadPanel.style.display = DisplayStyle.None;


        InteractionControlData data = new InteractionControlData
        {
            show = false,
            label = ""
        };

        _interactCoroutine = _gameUIControl.StartCoroutine(AnimateInteractionPanel(data, _interactPanel, () => _interactCoroutine = null));
        _grabCoroutine = _gameUIControl.StartCoroutine(AnimateInteractionPanel(data, _grabPanel, () => _grabCoroutine = null));
        _reloadCoroutine = _gameUIControl.StartCoroutine(AnimateInteractionPanel(data, _reloadPanel, () => _reloadCoroutine = null));
    }

    /// <summary>
    /// Updates the labels and visibility of the interaction, grab, and reload panels,
    /// and adjusts the reload progress indicator.
    /// Visibility animations are restarted only when a panel's visibility state changes.
    /// </summary>
    /// <param name="interact">Visibility and label data for the interaction panel.</param>
    /// <param name="grab">Visibility and label data for the grab panel.</param>
    /// <param name="reload">Visibility and label data for the reload panel.</param>
    /// <param name="reloadProgress">Horizontal progress value applied to the reload indicator.</param>
    public void UpdateInteraction(InteractionControlData interact, InteractionControlData grab, InteractionControlData reload, float reloadProgress)
    {
        _interactLabel.text = interact.label;
        if(_interactVisible != interact.show) {
            _interactVisible = interact.show;
            _gameUIControl.TerminateCoroutine(_interactCoroutine);
            _interactCoroutine = _gameUIControl.StartCoroutine(AnimateInteractionPanel(interact, _interactPanel, () => _interactCoroutine = null));
        }
        _grabLabel.text = grab.label;
        if(_grabVisible != grab.show) {
            _grabVisible = grab.show;
            _gameUIControl.TerminateCoroutine(_grabCoroutine);
            _grabCoroutine = _gameUIControl.StartCoroutine(AnimateInteractionPanel(grab, _grabPanel, () => _grabCoroutine = null));
        }

        if(_reloadVisible != reload.show) {
            _reloadVisible = reload.show;
            _gameUIControl.TerminateCoroutine(_reloadCoroutine);
            _reloadCoroutine = _gameUIControl.StartCoroutine(AnimateInteractionPanel(reload, _reloadPanel, () => _reloadCoroutine = null));

        }
        _reloadPanelAnimation.style.scale = new Scale(new Vector2(reloadProgress, 1f));
    }

    /// <summary>
    /// Animates a panel's visibility by applying its show or hide style,
    /// waiting for the scale transition to complete, and updating its display state.
    /// </summary>
    /// <param name="data">The desired visibility state of the panel.</param>
    /// <param name="panel">The visual element to animate.</param>
    /// <param name="onComplete">Callback invoked after the animation completes.</param>
    private IEnumerator AnimateInteractionPanel(InteractionControlData data, VisualElement panel, Action onComplete)
    {
        float target = data.show? 1f : 0.1f;
        if(data.show)
        {
            panel.style.display = DisplayStyle.Flex;
        }
        yield return null;
        if(data.show)
        {
            panel.RemoveFromClassList("container_hidden");
        }
        else
        {
            panel.AddToClassList("container_hidden");
        }
        while(panel.resolvedStyle.scale.value.x != target)
        {
            yield return null;
        }
        if(!data.show)
        {
            panel.style.display = DisplayStyle.None;
        }
        onComplete.Invoke();
    }
}

