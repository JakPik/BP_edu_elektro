/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: MainMenu
 */

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Manages the main menu UI, including button interactions, menu navigation,
/// and animated transitions between menu states.
/// </summary>
[Serializable]
public class MainMenu
{
    /// <summary>
    /// Duration of the main menu transition animation in seconds.
    /// </summary>
    [SerializeField] private float _animDuration = 0.8f;
    private VisualElement _mainMenuContainer;
    private VisualElement _mainMenuPanel;
    
    private Button _playButton;
    private Button _continueButton;
    private Button _quitButton;
    private Button _levelSelectButton;
    private Button _settingsButton;

    private const int ContinueButtonEnabledWidth = 500;
    private const int ContinueButtonDisabledWidth = 300;

    private Action<MenuTransitions> _transitonAction;

    /// <summary>
    /// Initializes the main menu, retrieves its UI elements, configures button
    /// states and labels based on saved progress, and registers button callbacks.
    /// </summary>
    /// <param name="mainMenuContainer">Root visual element containing the main menu.</param>
    /// <param name="transitionAction">Callback used to request transitions to other menu states.</param>
    public void InitMainMenu(VisualElement mainMenuContainer, Action<MenuTransitions> transitionAction)
    {
        _transitonAction = transitionAction;
        _mainMenuContainer = mainMenuContainer;

        _mainMenuPanel = _mainMenuContainer.Q<VisualElement>("MainMenuPanel");
        _mainMenuPanel.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        _mainMenuContainer.style.display = DisplayStyle.Flex;
        
        _playButton = _mainMenuContainer.Q<Button>("Play_Button");
        _continueButton = _mainMenuContainer.Q<Button>("ContinueButton");
        _quitButton = _mainMenuContainer.Q<Button>("Quit_Button");
        _levelSelectButton = _mainMenuContainer.Q<Button>("Levels");
        _settingsButton = _mainMenuContainer.Q<Button>("Settings");

        string continueLevelID = PersistanceManager.GetContninueLevelID()?? "";
        _continueButton.SetEnabled(continueLevelID != "");
        _continueButton.text = continueLevelID != "" ? "Pokračovat" + continueLevelID.Replace("Level_", " - Lv.") : "Pokračovat";
        _continueButton.style.width = continueLevelID != "" ? ContinueButtonEnabledWidth : ContinueButtonDisabledWidth;

        _playButton.text = "Hrát" + PersistanceManager.GetLatestLevelID().Replace("Level_", " - Lv.");
        
        _playButton.clicked += OnPlayButtonClicked;
        _continueButton.clicked += OnContinueButtonClicked;
        _quitButton.clicked += OnQuitButtonClicked;
        _levelSelectButton.clicked += OnLevelSelectClicked;
        _settingsButton.clicked += OnSettingsButtonClicked;

        _playButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());
        _continueButton.RegisterCallback<PointerEnterEvent>(evt => {
            if(_continueButton.enabledSelf) UIAudioManager.Instance?.PlayButtonHover();
        });
        _quitButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());
        _levelSelectButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());
        _settingsButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());

    }

    /// <summary>
    /// Starts a new game using the latest unlocked level and requests a transition
    /// to gameplay.
    /// </summary>
    private void OnPlayButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        PersistanceManager.SetLoadLevel();
        _transitonAction.Invoke(MenuTransitions.TO_GAME);
    }

    /// <summary>
    /// Loads the saved continue level and requests a transition to gameplay.
    /// </summary>
    private void OnContinueButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        PersistanceManager.SetLoadLevel(true);
        _transitonAction.Invoke(MenuTransitions.TO_GAME);
    }

    /// <summary>
    /// Plays the button click sound and requests application shutdown.
    /// </summary>
    private void OnQuitButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        Application.Quit();
    }

    /// <summary>
    /// Requests a transition from the main menu to the level selection screen.
    /// </summary>
    private void OnLevelSelectClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        _transitonAction.Invoke(MenuTransitions.MAIN_MENU_TO_LEVELS);
    }

    /// <summary>
    /// Requests a transition from the main menu to the settings screen.
    /// </summary>
    private void OnSettingsButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        _transitonAction.Invoke(MenuTransitions.MENU_TO_SETTINGS);
    }

    private void OnGeometryChanged(GeometryChangedEvent evt)
    {
        _mainMenuPanel.style.translate = new Translate(0,0, 0);
    }

    /// <summary>
    /// Animates the main menu panel horizontally between its visible and hidden positions.
    /// </summary>
    /// <returns>Coroutine that performs the transition over the configured duration.</returns>
    public IEnumerator AnimateTransition()
    {
        float start = _mainMenuPanel.resolvedStyle.translate.x;
        float end = start == 0f? -_mainMenuPanel.resolvedStyle.width: 0f;
        float elapsed = 0f;
        float t = 0f;

        yield return null;
        while(t < 1f)
        {
            elapsed += Time.deltaTime;
            t = Mathf.Clamp01(elapsed / _animDuration);

            _mainMenuPanel.style.translate = new Translate(
            Mathf.Lerp(start, end, t),
            0,
            0);
            yield return null;
        }

    }
}