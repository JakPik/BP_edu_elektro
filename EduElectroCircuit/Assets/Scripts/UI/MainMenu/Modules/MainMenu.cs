using System;
using System.Collections;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UIElements;

[System.Serializable]
public class MainMenu
{
    [SerializeField] private float _animDuration = 0.8f;
    private VisualElement _mainMenuContainer;
    private VisualElement _mainMenuPanel;
    
    private Button _playButton;
    private Button _continueButton;
    private Button _quitButton;
    private Button _levelSelectButton;
    private Button _settingsButton;

    private Action<MenuTransitions> _transitonAction;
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

        _continueButton.SetEnabled(PersistanceManager.GetContninueLevelID() != "");
        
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

    private void OnPlayButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        PersistanceManager.SetLoadLevel();
        _transitonAction.Invoke(MenuTransitions.TO_GAME);
    }

    private void OnContinueButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        PersistanceManager.SetLoadLevel(true);
        _transitonAction.Invoke(MenuTransitions.TO_GAME);
    }

    private void OnQuitButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        Application.Quit();
    }

    private void OnLevelSelectClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        _transitonAction.Invoke(MenuTransitions.MAIN_MENU_TO_LEVELS);
    }

    private void OnSettingsButtonClicked()
    {
        UIAudioManager.Instance.PlayButtonClick();
        _transitonAction.Invoke(MenuTransitions.MENU_TO_SETTINGS);
    }

    private void OnGeometryChanged(GeometryChangedEvent evt)
    {
        _mainMenuPanel.style.translate = new Translate(0,0, 0);
    }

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