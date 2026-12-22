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

/// <summary>
/// Central controller for in-game UI, managing pause and settings menus,
/// player interaction displays, level completion screens, and UI transitions.
/// Also coordinates gameplay input, scene loading, and UI-related event channels.
/// </summary>
public class GameUIControl : MonoBehaviour
{
    public static GameUIControl Instance;

    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private InputActionAsset _actionMap;
    private InputActionMap _gameplayMap;
    [SerializeField] private InputActionReference _pauseAction;
    [SerializeField] private GenericEventChannel<ReloadRequestEvent> _reloadRequest;
    [SerializeField] private GenericEventChannel<ReloadEvent> _reload;
    [SerializeField] private GenericEventChannel<RoomCommandEvent> _roomCommand;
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
    private VisualElement _savingIcon;

    private InteractionControl _interactionControl;
    
    private bool _paused;
    private bool _loading;

    private Coroutine _savingCoroutine;

    /// <summary>
    /// Initializes the UI controller singleton, retrieves the gameplay input map,
    /// and enables the GUI input map.
    /// </summary>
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

    /// <summary>
    /// Initializes the settings menu, publishes the current VFX level,
    /// loads the level description, and prepares the saving indicator.
    /// </summary>
    private void Start() {
        _settingsMenu.InitSettingsMenu(this, _uiDocument.rootVisualElement.Q<VisualElement>("SettingsPanel"), Transition, OnDataChange);
        _vfxLevelChangeChannel.RaiseEvent(this.name);
        (string levelName, string levelDescription) descriptor = PersistanceManager.GetLevelDescriptor();
        _levelLabel.text = descriptor.levelName;
        _levelDescription.text = descriptor.levelDescription;
        _savingIcon.style.display = DisplayStyle.None;

    }

    /// <summary>
    /// Retrieves the required UI Toolkit elements, initializes the level completion
    /// and interaction displays, and sets the initial pause menu visibility.
    /// </summary>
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

        _savingIcon = _playerGUI.Q<VisualElement>("SavingIcon");
        _savingIcon.AddToClassList("container_hidden");

        _levelEndDisplay = new LevelEndDisplay(this, _levelEndPanel);

        _levelEndPanel.style.display = DisplayStyle.None;

        _interactionControl = new InteractionControl(_playerGUI, this);
        SwitchVisibility(false, _pauseGUI);
    }

    /// <summary>
    /// Stops the specified coroutine if it is running.
    /// </summary>
    /// <param name="coroutine">The coroutine to terminate.</param>
    public void TerminateCoroutine(Coroutine coroutine)
    {
        if(coroutine != null) StopCoroutine(coroutine);
    }

    /// <summary>
    /// Updates the interaction, grab, and reload indicators displayed
    /// in the player HUD.
    /// </summary>
    /// <param name="interact">Interaction control visibility and label data.</param>
    /// <param name="grab">Grab control visibility and label data.</param>
    /// <param name="reload">Reload control visibility and label data.</param>
    /// <param name="reloadProgress">Current reload progress.</param>
    public void UpdateInteraction(InteractionControlData interact, InteractionControlData grab, InteractionControlData reload, float reloadProgress)
    {
        //UnityEngine.Cursor.lockState = CursorLockMode.None;
        _interactionControl.UpdateInteraction(interact, grab, reload, reloadProgress);
    }

    private void OnButtonHover(PointerEnterEvent evt)
    {
        UIAudioManager.Instance?.PlayButtonHover();
    }

    void OnEnable()
    {
        _pauseAction.action.started += OnPause;
        _resumeButton.clicked += OnResumePressed;
        _restartButton.clicked += OnRestartPressed;
        _settingsButton.clicked += OnSettingsPressed;
        _mainMenuButton.clicked += OnMainMenuPressed;

        _resumeButton.RegisterCallback<PointerEnterEvent>(OnButtonHover);
        _restartButton.RegisterCallback<PointerEnterEvent>(OnButtonHover);
        _settingsButton.RegisterCallback<PointerEnterEvent>(OnButtonHover);
        _mainMenuButton.RegisterCallback<PointerEnterEvent>(OnButtonHover);

        _levelEndDisplay.OnEnable();
        _reload.OnEventRaised += OnReload;
        _roomCommand.OnEventRaised += OnRoomCommand;
    }

    void OnDisable()
    {
        _pauseAction.action.started -= OnPause;
        _resumeButton.clicked -= OnResumePressed;
        _restartButton.clicked -= OnRestartPressed;
        _settingsButton.clicked -= OnSettingsPressed;
        _mainMenuButton.clicked -= OnMainMenuPressed;

        _resumeButton.UnregisterCallback<PointerEnterEvent>(OnButtonHover);
        _restartButton.UnregisterCallback<PointerEnterEvent>(OnButtonHover);
        _settingsButton.UnregisterCallback<PointerEnterEvent>(OnButtonHover);
        _mainMenuButton.UnregisterCallback<PointerEnterEvent>(OnButtonHover);

        _levelEndDisplay.OnDisable();
        _reload.OnEventRaised -= OnReload;
        _roomCommand.OnEventRaised -= OnRoomCommand;
    }

    /// <summary>
    /// Handles room commands and displays the saving indicator when
    /// a save operation is requested.
    /// </summary>
    /// <param name="event">The received room command event.</param>
    private void OnRoomCommand(RoomCommandEvent @event)
    {
        if(@event.Command == RoomCommand.SAVE)
        {
            if(_savingCoroutine == null) _savingCoroutine = StartCoroutine(ShowSavingIcon());
        }
    }

    private void OnResumePressed()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        OnResume();
    }

    private void OnRestartPressed()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        OnRestart();
    }

    private void OnSettingsPressed()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        OnSettings();
    }

    public void OnMainMenuPressed()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        OnMainMenu();
    }

    /// <summary>
    /// Updates the loading state based on the received level reload event.
    /// Also refreshes the VFX quality when loading finishes.
    /// </summary>
    /// <param name="event">The received reload event.</param>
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

    /// <summary>
    /// Handles the pause input, ignoring requests during loading.
    /// Toggles between the pause menu and gameplay HUD while updating
    /// cursor state and gameplay input.
    /// </summary>
    /// <param name="context">The input action callback context.</param>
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

    /// <summary>
    /// Resumes gameplay by restoring the player HUD, locking the cursor,
    /// hiding the pause menu, and re-enabling gameplay input.
    /// </summary>
    private void OnResume()
    {
        _paused = false;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        SwitchVisibility(true, _playerGUI);
        SwitchVisibility(false, _pauseGUI);
        LockControls(false);
    }

    /// <summary>
    /// Starts the level restart sequence, including the screen fade,
    /// UI restoration, and reload request.
    /// </summary>
    private void OnRestart()
    {
        StartCoroutine(Restart());
    }

    /// <summary>
    /// Opens the settings menu through the corresponding UI transition.
    /// </summary>
    private void OnSettings()
    {
        Transition(MenuTransitions.MENU_TO_SETTINGS);
    }

    /// <summary>
    /// Starts the transition to the main menu.
    /// </summary>
    private void OnMainMenu()
    {
        StartCoroutine(SceneTransition(PersistanceManager.GetMainMenuID()));
    }

    /// <summary>
    /// Starts loading the next level and restores the gameplay cursor state.
    /// </summary>
    public void OnNextLevel()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;

        StartCoroutine(SceneTransition(PersistanceManager.GetLevelIDToLoad()));
    }

    /// <summary>
    /// Forwards the completed level results and improvement data
    /// to the level completion display.
    /// </summary>
    /// <param name="levelData">The results and grades achieved in the completed level.</param>
    /// <param name="levelImprovements">Information about improvements over previous results.</param>
    public void OnLevelEnd(DifficultyData levelData, LevelImprovements levelImprovements)
    {
        _levelEndDisplay.OnLevelEnd(levelData, levelImprovements);
    }

    /// <summary>
    /// Enables or disables the gameplay input action map.
    /// </summary>
    /// <param name="lockControls">Whether gameplay input should be disabled.</param>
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

    #region Coroutines

    private void OnDataChange()
    {
        StartCoroutine(UpdateData());
    }

    /// <summary>
    /// Refreshes settings data while the screen is faded out,
    /// preventing intermediate UI changes from being displayed.
    /// </summary>
    private IEnumerator UpdateData()
    {
        yield return StartCoroutine(Fade(true));
        _settingsMenu.UpdateData();
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Fade(false));
    }

    /// <summary>
    /// Starts the requested UI transition.
    /// </summary>
    /// <param name="transition">The transition to perform.</param>
    public void Transition(MenuTransitions transition)
    {
        StartCoroutine(AnimateTransition(transition));
    }

    /// <summary>
    /// Executes the requested menu transition, coordinating animations,
    /// audio feedback, and panel visibility.
    /// </summary>
    /// <param name="transition">The transition to perform.</param>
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
            case MenuTransitions.SHOW_LEVEL_END_PANEL:
                SwitchVisibility(false, _playerGUI);
                _levelEndPanel.style.display = DisplayStyle.Flex;
                SwitchVisibility(true, _levelEndPanel);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// Displays the saving indicator, waits for its fade-in transition,
    /// keeps it visible briefly, and then hides it again.
    /// </summary>
    private IEnumerator ShowSavingIcon()
    {
        _savingIcon.style.display = DisplayStyle.Flex;
        yield return new WaitForSeconds(0.1f);
        _savingIcon.RemoveFromClassList("container_hidden");
        while(_savingIcon.resolvedStyle.opacity != 1f)
        {
            yield return null;
        }
        yield return new WaitForSeconds(2.0f);
        _savingIcon.AddToClassList("container_hidden");
        while(_savingIcon.resolvedStyle.opacity != 0f)
        {
            yield return null;
        }
        _savingIcon.style.display = DisplayStyle.None;
        _savingCoroutine = null;
    }

    /// <summary>
    /// Fades the screen to black, restores the appropriate UI state,
    /// and requests a level reload.
    /// </summary>
    private IEnumerator Restart()
    {
        _loading = true;
        _paused = false;
        yield return StartCoroutine(Fade(true));
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        SwitchVisibility(true, _playerGUI);
        SwitchVisibility(false, _pauseGUI);
        LockControls(false);
        _reloadRequest?.RaiseEvent(new ReloadRequestEvent(true), this.name);
    }

    /// <summary>
    /// Animates the pause menu panel between its visible and hidden positions.
    /// </summary>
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

    /// <summary>
    /// Fades the screen to black and loads the specified scene.
    /// </summary>
    /// <param name="scene">The name or identifier of the scene to load.</param>
    private IEnumerator SceneTransition(string scene)
    {
        SwitchVisibility(false, _levelEndPanel);
        yield return StartCoroutine(Fade(true));
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(scene);
    }

    /// <summary>
    /// Fades the screen in or out and temporarily blocks gameplay input
    /// while the transition is active.
    /// </summary>
    /// <param name="fadeIn">Whether to fade the screen to black or reveal the scene.</param>
    public IEnumerator Fade(bool fadeIn)
    {
        StyleFloat target = fadeIn ? 1f : 0f;
        if (fadeIn)
        {
            _fadePanel.pickingMode = PickingMode.Position;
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
        if (!fadeIn) _fadePanel.pickingMode = PickingMode.Ignore;
    }

    #endregion

    /// <summary>
    /// Changes the visibility of a visual element by applying the corresponding
    /// panel visibility USS classes.
    /// </summary>
    /// <param name="visible">Whether the element should be visible.</param>
    /// <param name="element">The visual element whose visibility should change.</param>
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