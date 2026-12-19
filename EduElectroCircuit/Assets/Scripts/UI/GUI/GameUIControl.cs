/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: GameUIControl
 */

using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class GameUIControl : MonoBehaviour
{
    public static GameUIControl Instance;

    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private InputActionAsset _actionMap;
    private InputActionMap _gameplayMap;
    [SerializeField] private InputActionReference _pauseAction;
    [SerializeField] private GenericEventChannel<ReloadRequestEvent> _reloadRequest;
    [SerializeField] private GenericEventChannel<ReloadEvent> _reload;
    [SerializeField] private GenericVoidEventChannel _vfxLevelChangeChannel;
    [SerializeField] private SettingsMenu _settingsMenu;
    [SerializeField] private float _animDuration = 0.5f;

    private LevelEndDisplay _levelEndDisplay;


    private VisualElement _pauseGUI;
    private VisualElement _pauseGUIPanel;
    private Label _levelLabel;
    private Label _levelDescription;

    private Button _resumeButton;
    private Button _restartButton;
    private Button _settingsButton;
    private Button _mainMenuButton;

    private VisualElement _playerGUI;

    private VisualElement _fadePanel;

    private VisualElement _levelEndPanel;

    private VisualElement _settingsMenuPanel;
    

    private InteractionControl _interactionControl;

    
    private bool _paused;
    private bool _loading;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
        SetUpGUI();
        _gameplayMap = _actionMap.FindActionMap("Gameplay");
        _actionMap.FindActionMap("GUI").Enable();
    }

    private void Start() {
        _settingsMenu.InitSettingsMenu(this, _uiDocument.rootVisualElement.Q<VisualElement>("SettingsPanel"), Transition, OnDataChange);
        _vfxLevelChangeChannel.RaiseEvent(this.name);
        (string levelName, string levelDescription) descriptor = PersistanceManager.GetLevelDescriptor();
        _levelLabel.text = descriptor.levelName;
        _levelDescription.text = descriptor.levelDescription;
    }

    public void SetUpGUI()
    {
        _pauseGUI = _uiDocument.rootVisualElement.Q<VisualElement>("PauseGUI");
        _pauseGUIPanel = _uiDocument.rootVisualElement.Q<VisualElement>("PausePanel");
        _playerGUI = _uiDocument.rootVisualElement.Q<VisualElement>("PlayerGUI");
        _fadePanel = _uiDocument.rootVisualElement.Q<VisualElement>("Fade");
        _levelEndPanel = _uiDocument.rootVisualElement.Q<VisualElement>("LevelEnd");
        _settingsMenuPanel = _uiDocument.rootVisualElement.Q<VisualElement>("SettingsPanel");

        _levelLabel = _pauseGUIPanel.Q<Label>("LevelLabel");
        _levelDescription = _pauseGUIPanel.Q<Label>("LevelDescription");
        _resumeButton = _pauseGUIPanel.Q<Button>("ResumeButton");
        _restartButton = _pauseGUIPanel.Q<Button>("RestartButton");
        _settingsButton = _pauseGUIPanel.Q<Button>("SettingsButton");
        _mainMenuButton = _pauseGUIPanel.Q<Button>("MainMenuButton");

        _levelEndDisplay = new LevelEndDisplay(this, _levelEndPanel);

        _levelEndPanel.style.display = DisplayStyle.None;

        _interactionControl = new InteractionControl(_playerGUI, this);
        SwitchVisibility(false, _pauseGUI);
    }

    public void Transition(MenuTransitions transition)
    {
        StartCoroutine(AnimateTransition(transition));
    }

    private IEnumerator AnimateTransition(MenuTransitions transition)
    {
        switch(transition)
        {
            case MenuTransitions.SETTINGS_TO_MENU:
                UIAudioManager.Instance.PlaySlide(false);
                yield return StartCoroutine(_settingsMenu.AnimateTransition());
                yield return new WaitForSeconds(0.1f);
                UIAudioManager.Instance.PlaySlide(true);
                yield return StartCoroutine(AnimatePauseMenuTransition());
            break;
            case MenuTransitions.MENU_TO_SETTINGS:
                UIAudioManager.Instance.PlaySlide(false);
                yield return StartCoroutine(AnimatePauseMenuTransition());
                yield return new WaitForSeconds(0.1f);
                UIAudioManager.Instance.PlaySlide(true);
                yield return StartCoroutine(_settingsMenu.AnimateTransition());
            break;
            default:
                break;
        }
    }

    private void OnDataChange()
    {
        StartCoroutine(UpdateData());
    }

    private IEnumerator UpdateData()
    {
        yield return StartCoroutine(Fade(true));
        _settingsMenu.UpdateData();
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Fade(false));
    }

    private IEnumerator AnimatePauseMenuTransition()
    {
        float start = _pauseGUIPanel.resolvedStyle.translate.y;
        float end = start == 0f? -_pauseGUIPanel.resolvedStyle.height: 0f;
        float elapsed = 0f;
        float t = 0f;

        yield return null;
        while(t < 1f)
        {
            elapsed += Time.deltaTime;
            t = Mathf.Clamp01(elapsed / _animDuration);

            _pauseGUIPanel.style.translate = new Translate(
            0,
            Mathf.Lerp(start, end, t),
            0);
            yield return null;
        }
    }

    public void PlayerGUION(bool active)
    {
        SwitchVisibility(active, _playerGUI);
    }

    public Coroutine RunCoroutine(IEnumerator enumerator)
    {
        return StartCoroutine(enumerator);
    }

    public void TerminateCoroutine(Coroutine coroutine)
    {
        if(coroutine != null) StopCoroutine(coroutine);
    }

    void OnEnable()
    {
        _pauseAction.action.started += OnPause;
        _resumeButton.clicked += OnResume;
        _restartButton.clicked += OnRestart;
        _settingsButton.clicked += OnSettings;
        _mainMenuButton.clicked += OnMainMenu;

        _resumeButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
        _restartButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
        _settingsButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
        _mainMenuButton.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());

        _levelEndDisplay.OnEnable();
        _reload.OnEventRaised += OnReload;
    }

    void OnDisable()
    {
        _pauseAction.action.started -= OnPause;
        _resumeButton.clicked -= OnResume;
        _restartButton.clicked -= OnRestart;
        _settingsButton.clicked -= OnSettings;
        _mainMenuButton.clicked -= OnMainMenu;
        _levelEndDisplay.OnDisable();
        _reload.OnEventRaised -= OnReload;
    }

    private void OnReload(ReloadEvent @event)
    {
        if(@event.LoadingState == LevelLoadingStates.LOADING_START)
        {
            _loading = true;
        }
        if(@event.LoadingState == LevelLoadingStates.LOADING_FINISHED)
        {
            _vfxLevelChangeChannel.RaiseEvent(this.name);
            _loading = false;
        }
        if(@event.LoadingState == LevelLoadingStates.RELOAD_FINISHED) _loading = false;
    }

    public void UpdateInteraction(InteractionControlData interact, InteractionControlData grab)
    {
        //UnityEngine.Cursor.lockState = CursorLockMode.None;
        _interactionControl.UpdateInteraction(interact, grab);
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        if(_loading) return;
        if(_paused)
        {
            OnResume();
            return;
        }
        _paused = true;
        LockControls();
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        SwitchVisibility(true, _pauseGUI);
        SwitchVisibility(false, _playerGUI);
    }

    private void OnResume()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        _paused = false;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        SwitchVisibility(true, _playerGUI);
        SwitchVisibility(false, _pauseGUI);
        LockControls(false);
    }

    private void OnRestart()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        StartCoroutine(Restart());
    }

    private void OnSettings()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        Transition(MenuTransitions.MENU_TO_SETTINGS);
    }

    public void OnMainMenu()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        StartCoroutine(SceneTransition(PersistanceManager.GetMainMenuID()));
    }

    public void OnNextLevel()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;

        StartCoroutine(SceneTransition(PersistanceManager.GetLevelIDToLoad()));
    }

    public void OnLevelEnd(DifficultyData levelData, LevelImprovements levelImprovements)
    {
        _levelEndDisplay.OnLevelEnd(levelData, levelImprovements);
    }

    public void LockControls(bool lockControls = true)
    {
        if(lockControls)
        {
            _gameplayMap.Disable();
        }
        else
        {
            _gameplayMap.Enable();
        }
    }

    private IEnumerator SceneTransition(string scene)
    {
        SwitchVisibility(false, _levelEndPanel);
        yield return StartCoroutine(Fade(true));
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(scene);
    }

    public IEnumerator Fade(bool fadeIn)
    {
        StyleFloat target = fadeIn ? 1f : 0f;
        if (fadeIn)
        {
            _fadePanel.AddToClassList("fade-in");
        }
        else
        {
            _fadePanel.RemoveFromClassList("fade-in");
        }
        while (_fadePanel.resolvedStyle.opacity != target)
        {
            yield return null;
        }
        if(!_paused) {
            if (fadeIn)
            {
                _gameplayMap.Disable();
            }
            else
            {
                _gameplayMap.Enable();
            }
        }
    }

    private IEnumerator Restart()
    {
        _loading = true;
        yield return StartCoroutine(Fade(true));
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        SwitchVisibility(true, _playerGUI);
        SwitchVisibility(false, _pauseGUI);
        _reloadRequest?.RaiseEvent(new ReloadRequestEvent(true), this.name);
    }

    public void SwitchPanels(GUI_Transition transition)
    {
        switch(transition)
        {
            case GUI_Transition.SHOW_LEVEL_END_PANEL:
                SwitchVisibility(false, _playerGUI);
                _levelEndPanel.style.display = DisplayStyle.Flex;
                SwitchVisibility(true, _levelEndPanel);
                break;
        }
    }

    private void SwitchVisibility(bool visible, VisualElement element)
    {
        if(visible)
        {
             element.RemoveFromClassList("panel-hidden");
             element.AddToClassList("panel-visible");
        }
        else
        {
             element.RemoveFromClassList("panel-visible");
             element.AddToClassList("panel-hidden");
        }
       
    }
}