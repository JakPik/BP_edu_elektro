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

    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private float animSpeedIn = 3.5f;
    [SerializeField] private float animSpeedOut = 1.0f;
    [SerializeField] private InputActionAsset _actionMap;
    private InputActionMap _gameplayMap;
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private GenericEventChannel<ReloadRequestEvent> reloadRequest;
    [SerializeField] private GenericEventChannel<ReloadEvent> reload;
    [SerializeField] private GenericEventChannel<VFXLevelChange> vfxLevelChangeChannel;

    private LevelEndDisplay _levelEndDisplay;


    private VisualElement _pauseGUI;
    private Button _resumeButton;
    private Button _restartButton;
    private Button _settingsButton;
    private Button _mainMenuButton;

    private VisualElement _playerGUI;

    private VisualElement _fadePanel;

    private VisualElement _levelEndPanel;
    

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
        vfxLevelChangeChannel.RaiseEvent(new VFXLevelChange(PersistanceManager.IsLowVFXEnabled() ? VFXLevel.LOW_VFX: VFXLevel.HIGH_VFX), this.name);
    }

    public void SetUpGUI()
    {
        _pauseGUI = uiDocument.rootVisualElement.Q<VisualElement>("PauseGUI");
        _playerGUI = uiDocument.rootVisualElement.Q<VisualElement>("PlayerGUI");
        _fadePanel = uiDocument.rootVisualElement.Q<VisualElement>("Fade");
        _levelEndPanel = uiDocument.rootVisualElement.Q<VisualElement>("LevelEnd");

        _resumeButton = uiDocument.rootVisualElement.Q<Button>("ResumeButton");
        _restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        _settingsButton = uiDocument.rootVisualElement.Q<Button>("SettingsButton");
        _mainMenuButton = uiDocument.rootVisualElement.Q<Button>("MainMenuButton");

        _levelEndDisplay = new LevelEndDisplay(this, _levelEndPanel);

        _levelEndPanel.style.display = DisplayStyle.None;

        _interactionControl = new InteractionControl(_playerGUI, this);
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
        pauseAction.action.started += OnPause;
        _resumeButton.clicked += OnResume;
        _restartButton.clicked += OnRestart;
        _settingsButton.clicked += OnSettings;
        _mainMenuButton.clicked += OnMainMenu;
        _levelEndDisplay.OnEnable();
        reload.OnEventRaised += OnReload;
    }

    void OnDisable()
    {
        pauseAction.action.started -= OnPause;
        _resumeButton.clicked -= OnResume;
        _restartButton.clicked -= OnRestart;
        _settingsButton.clicked -= OnSettings;
        _mainMenuButton.clicked -= OnMainMenu;
        _levelEndDisplay.OnDisable();
        reload.OnEventRaised -= OnReload;
    }

    private void OnReload(ReloadEvent @event)
    {
        if(@event.LoadingState == LevelLoadingStates.LOADING_START)
        {
            _loading = true;
        }
        if(@event.LoadingState == LevelLoadingStates.LOADING_FINISHED)
        {
            vfxLevelChangeChannel.RaiseEvent(new VFXLevelChange(PersistanceManager.IsLowVFXEnabled() ? VFXLevel.LOW_VFX: VFXLevel.HIGH_VFX), this.name);
            _loading = false;
        }
        if(@event.LoadingState == LevelLoadingStates.RELOAD_FINISHED) _loading = false;
    }

    public void UpdateInteraction(InteractionControlData interact, InteractionControlData grab)
    {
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
        Time.timeScale = 0f;
        SwitchVisibility(true, _pauseGUI);
        SwitchVisibility(false, _playerGUI);
    }

    private void OnResume()
    {
        _paused = false;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
        SwitchVisibility(true, _playerGUI);
        SwitchVisibility(false, _pauseGUI);
        LockControls(false);
    }

    private void OnRestart()
    {
        Time.timeScale = 1f;

        StartCoroutine(Restart());
    }

    private void OnSettings()
    {

    }

    public void OnMainMenu()
    {
        Time.timeScale = 1f;
        StartCoroutine(SceneTransition(PersistanceManager.GetMainMenuID()));
    }

    public void OnNextLevel()
    {
        Time.timeScale = 1f;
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
        if (fadeIn)
        {
            _gameplayMap.Disable();
        }
        else
        {
            _gameplayMap.Enable();
        }
    }

    private IEnumerator Restart()
    {
        _loading = true;
        yield return StartCoroutine(Fade(true));
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        SwitchVisibility(true, _playerGUI);
        SwitchVisibility(false, _pauseGUI);
        reloadRequest?.RaiseEvent(new ReloadRequestEvent(true), this.name);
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