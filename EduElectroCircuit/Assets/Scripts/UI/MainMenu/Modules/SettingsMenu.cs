/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: SettingsMenu
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;

/// <summary>
/// Manages the settings menu, including graphics, audio and control preferences.
/// Handles loading, editing, reverting and saving settings, as well as menu transitions.
/// </summary>
[Serializable]
public class SettingsMenu
{
    [SerializeField] private GenericVoidEventChannel _vfxLevelChangeChannel;
    [SerializeField] private AudioMixer _audioMixer;

    [SerializeField] private float _animDuration = 0.8f;

    private VisualElement _settingsMenuContainer;

    private VisualElement _graphicsPanel;
    private DropdownField _resolutionField;
    private DropdownField _vfxField;
    private Toggle _fullScreenToggle;

    private VisualElement _soundPanel;
    private Slider _masterVolumeSlider;
    private Label _masterVolumeValue;
    private Slider _musicVolumeSlider;
    private Label _musicVolumeValue;
    private Slider _sfxVolumeSlider;
    private Label _sfxVolumeValue;

    private VisualElement _controlsPanel;
    private Slider _cameraSensitivitySlider;
    private TextField _cameraSensitivityValue;

    private VisualElement _buttonsPanel;
    private Button _back;
    private Button _revert;
    private Button _save;

    private bool _dataChanged = false;
    private bool _manualDataOveride = false;

    private GameDataDTO _currentGameDataSettings;

    private Action<MenuTransitions> _transitionAction;
    private Action _dataChangeAction;
    private MonoBehaviour _runner;

    private List<string> _resolutions;

    /// <summary>
    /// Initializes the settings menu, retrieves its UI elements, registers callbacks
    /// and connects user input to settings updates.
    /// </summary>
    /// <param name="runner">MonoBehaviour used to run settings-related coroutines.</param>
    /// <param name="settingsMenuContainer">Root visual element containing the settings menu.</param>
    /// <param name="transitionAction">Callback used to request menu transitions.</param>
    /// <param name="dataChangeAction">Callback invoked when settings are applied or reverted.</param>
    public void InitSettingsMenu(MonoBehaviour runner, VisualElement settingsMenuContainer, Action<MenuTransitions> transitionAction, Action dataChangeAction)
    {
        _runner = runner;
        _settingsMenuContainer = settingsMenuContainer;
        _transitionAction = transitionAction;
        _dataChangeAction = dataChangeAction;

        _graphicsPanel = _settingsMenuContainer.Q<VisualElement>("Graphics");
        _soundPanel = _settingsMenuContainer.Q<VisualElement>("Sound");
        _controlsPanel = _settingsMenuContainer.Q<VisualElement>("Controls");
        _buttonsPanel = _settingsMenuContainer.Q<VisualElement>("Buttons");

        _settingsMenuContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);

        _resolutionField = _graphicsPanel.Q<DropdownField>("ResolutionField");
        _vfxField = _graphicsPanel.Q<DropdownField>("VFXField");
        _fullScreenToggle = _graphicsPanel.Q<Toggle>("FullScreenToggle");

        VisualElement panel = _soundPanel.Q<VisualElement>("MasterVolume");
        _masterVolumeSlider = panel.Q<Slider>("Slider");
        _masterVolumeValue = panel.Q<Label>("Value");

        panel = _soundPanel.Q<VisualElement>("MusicVolume");
        _musicVolumeSlider = panel.Q<Slider>("Slider");
        _musicVolumeValue = panel.Q<Label>("Value");

        panel = _soundPanel.Q<VisualElement>("SFXVolume");
        _sfxVolumeSlider = panel.Q<Slider>("Slider");
        _sfxVolumeValue = panel.Q<Label>("Value");

        panel = _controlsPanel.Q<VisualElement>("CameraSensitivity");
        _cameraSensitivitySlider = panel.Q<Slider>("Slider");
        _cameraSensitivityValue = panel.Q<TextField>("Value");

        _back = _buttonsPanel.Q<Button>("Back");
        _revert = _buttonsPanel.Q<Button>("Revert");
        _save = _buttonsPanel.Q<Button>("Save");

        _back.clicked += OnBack;
        _revert.clicked += OnRevert;
        _save.clicked += OnSave;

        _back.RegisterCallback<PointerEnterEvent>(evt => {
            if(_back.enabledSelf) UIAudioManager.Instance?.PlayButtonHover();
        });
        _revert.RegisterCallback<PointerEnterEvent>(evt => {
            if(_revert.enabledSelf) UIAudioManager.Instance?.PlayButtonHover();
        });
        _save.RegisterCallback<PointerEnterEvent>(evt => {
            if(_save.enabledSelf) UIAudioManager.Instance?.PlayButtonHover();
        });

        _resolutionField.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
        _resolutionField.RegisterCallback<PointerDownEvent>(evt => UIAudioManager.Instance?.PlayButtonClick());

        _resolutionField.RegisterValueChangedCallback(evt =>
        {
            string[] resolution = evt.newValue.Split(" x ");
            if(resolution.Length != 2) return;
            _currentGameDataSettings.resolutionWidth = int.Parse(resolution[0]);
            _currentGameDataSettings.resolutionHeight = int.Parse(resolution[1]);
            if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        });

        _vfxField.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
        _vfxField.RegisterCallback<PointerDownEvent>(evt => UIAudioManager.Instance?.PlayButtonClick());

        _vfxField.RegisterValueChangedCallback(evt =>
        {
            _currentGameDataSettings.vfxLevel = VFXLevelExt.ParseToVFXLevel(evt.newValue);
            if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        });

        _fullScreenToggle.RegisterValueChangedCallback(evt =>
        {
           _currentGameDataSettings.fullScreenMode = evt.newValue;
           UIAudioManager.Instance?.PlayToggle(evt.newValue);
           if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        });

        _masterVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            _audioMixer.SetFloat("MasterVol", GetAudioDbValue(evt.newValue));

            _currentGameDataSettings.masterVolume = evt.newValue;
            _masterVolumeValue.text = (evt.newValue * 100f).ToString("F0") + "%";
            if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        });

        _musicVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            _audioMixer.SetFloat("MusicVol", GetAudioDbValue(evt.newValue));

            _currentGameDataSettings.musicVolume = evt.newValue;
            _musicVolumeValue.text = (evt.newValue * 100f).ToString("F0") + "%";
            if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        });

        _sfxVolumeSlider.RegisterValueChangedCallback(evt =>
        {
            _audioMixer.SetFloat("SFXVol", GetAudioDbValue(evt.newValue));
            
            _currentGameDataSettings.sfxVolume = evt.newValue;
            _sfxVolumeValue.text = (evt.newValue * 100f).ToString("F0") + "%";
            if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        });

        _cameraSensitivitySlider.RegisterValueChangedCallback(evt =>
        {
            float sensitivityValue = Mathf.Round(evt.newValue * 100f) / 100f;
            _currentGameDataSettings.cameraSensitivity = sensitivityValue;
            _cameraSensitivityValue.SetValueWithoutNotify(sensitivityValue.ToString());
            if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        });

        _cameraSensitivityValue.RegisterCallback<FocusOutEvent>(evt =>
        {
            ApplyCameraSensitivityFromTextField();
        });

        _cameraSensitivityValue.RegisterCallback<KeyDownEvent>(evt =>
        {
            if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
            {
                ApplyCameraSensitivityFromTextField();
            }
        });

        InitFieldCallbacks();
    }

    /// <summary>
    /// Applies the camera sensitivity entered in the text field.
    /// Clamps the value to the supported range and synchronizes the slider and settings data.
    /// Restores the previous value if the input cannot be parsed.
    /// </summary>
    private void ApplyCameraSensitivityFromTextField()
    {
        string newValue = _cameraSensitivityValue.value.Replace(".", ",");
        if(float.TryParse(newValue, out float sensitivityValue))
        {
            sensitivityValue = Mathf.Round(sensitivityValue * 100f) / 100f;
            if(sensitivityValue >= 1) sensitivityValue = 1f;
            if(sensitivityValue <= 0) sensitivityValue = 0.01f;
            _currentGameDataSettings.cameraSensitivity = sensitivityValue;
            _cameraSensitivitySlider.SetValueWithoutNotify(sensitivityValue);
            _cameraSensitivityValue.SetValueWithoutNotify(sensitivityValue.ToString("F2"));
            if(!_manualDataOveride && !_dataChanged)
            {
                _dataChanged = true;
                OnDataChange();
            }
        }
        else
        {
            _cameraSensitivityValue.SetValueWithoutNotify(_currentGameDataSettings.cameraSensitivity.ToString());
            _cameraSensitivitySlider.SetValueWithoutNotify(_currentGameDataSettings.cameraSensitivity);
        }
    }

    /// <summary>
    /// Loads the current saved settings, applies the display and audio configuration,
    /// and raises the VFX level change event.
    /// </summary>
    public void UpdateData()
    {
        _currentGameDataSettings = PersistanceManager.GetGameData();

        Screen.SetResolution(
            _currentGameDataSettings.resolutionWidth, 
            _currentGameDataSettings.resolutionHeight, 
            _currentGameDataSettings.fullScreenMode ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed
        );

        _vfxLevelChangeChannel.RaiseEvent("Settings Menu");

        _audioMixer.SetFloat("MasterVol", GetAudioDbValue(_currentGameDataSettings.masterVolume));
        _audioMixer.SetFloat("MusicVol", GetAudioDbValue(_currentGameDataSettings.musicVolume));
        _audioMixer.SetFloat("SFXVol", GetAudioDbValue(_currentGameDataSettings.sfxVolume));
    }

    /// <summary>
    /// Converts a normalized audio volume value to decibels for the audio mixer.
    /// Returns -80 dB for values close to zero to avoid taking the logarithm of zero.
    /// </summary>
    /// <param name="volume">Normalized volume value.</param>
    /// <returns>Corresponding volume in decibels.</returns>
    private float GetAudioDbValue(float volume)
    {
        return volume > 0.0001f ? Mathf.Log10(volume) * 20f : -80f;
    }

    private void OnGeometryChanged(GeometryChangedEvent evt)
    {
        _settingsMenuContainer.style.translate = new Translate(0,
            -_settingsMenuContainer.resolvedStyle.height, 0);
    }

    /// <summary>
    /// Requests a transition from the settings menu back to the main menu.
    /// </summary>
    private void OnBack()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        _transitionAction.Invoke(MenuTransitions.SETTINGS_TO_MENU);
    }

    /// <summary>
    /// Starts the process of reverting settings to their saved or default values.
    /// </summary>
    private void OnRevert()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        if(!_manualDataOveride) _runner.StartCoroutine(Revert());
    }

    /// <summary>
    /// Reverts settings to their saved values or restores the default configuration.
    /// Temporarily suppresses change callbacks while updating the UI and applying settings.
    /// </summary>
    /// <returns>Coroutine that performs the revert operation.</returns>
    private IEnumerator Revert()
    {
        _manualDataOveride = true;
        if(_dataChanged)
        {
            InitFieldCallbacks();
            UpdateData();
        }
        else
        {
            // Reset Default values
            PersistanceManager.RevertDefaultGameData();
            _dataChangeAction.Invoke();
            InitFieldCallbacks();
            // Fade In/Out to change settings
        }
        yield return new WaitForSeconds(0.2f);
        _manualDataOveride = false;
        OnDataChange();
    }

    /// <summary>
    /// Starts saving the current settings.
    /// </summary>
    private void OnSave()
    {
        UIAudioManager.Instance?.PlayButtonClick();
        if(!_manualDataOveride) _runner.StartCoroutine(Save());
    }

    /// <summary>
    /// Saves the current settings and applies them through the data change callback.
    /// Temporarily suppresses change callbacks while saving.
    /// </summary>
    /// <returns>Coroutine that performs the save operation.</returns>
    private IEnumerator Save()
    {
        _manualDataOveride = true;
        _currentGameDataSettings.defaultValues = false;
        PersistanceManager.SaveGamedata(_currentGameDataSettings);
        _dataChangeAction.Invoke();
        yield return new WaitForSeconds(0.2f);
        _manualDataOveride = false;
        _dataChanged = false;
        OnDataChange();
    }

    /// <summary>
    /// Updates the enabled state and labels of the Back, Revert and Save buttons
    /// according to whether settings have been modified.
    /// </summary>
    private void OnDataChange()
    {
        if(_dataChanged)
        {
            _save.SetEnabled(true);
            _back.SetEnabled(false);
            _revert.SetEnabled(true);
            _revert.text = "Zrušit změny";
        }
        else
        {
            _save.SetEnabled(false);
            _back.SetEnabled(true);
            _revert.SetEnabled(!_currentGameDataSettings.defaultValues);
            _revert.text = "Výchozí nastavení";
        }
    }

    /// <summary>
    /// Reloads settings data and synchronizes all settings controls without
    /// triggering their value-changed callbacks.
    /// </summary>
    private void InitFieldCallbacks()
    {
        _currentGameDataSettings = PersistanceManager.GetGameData();
        PopulateVFXField();
        PopulateResolutionsFiled();
        _fullScreenToggle.value = _currentGameDataSettings.fullScreenMode;

        _masterVolumeSlider.SetValueWithoutNotify(_currentGameDataSettings.masterVolume);
        _masterVolumeValue.text = (_currentGameDataSettings.masterVolume * 100f).ToString("F0") + "%";

        _musicVolumeSlider.SetValueWithoutNotify(_currentGameDataSettings.musicVolume);
        _musicVolumeValue.text = (_currentGameDataSettings.musicVolume * 100f).ToString("F0") + "%";

        _sfxVolumeSlider.SetValueWithoutNotify(_currentGameDataSettings.sfxVolume);
        _sfxVolumeValue.text = (_currentGameDataSettings.sfxVolume * 100f).ToString("F0") + "%";

        _cameraSensitivitySlider.SetValueWithoutNotify(_currentGameDataSettings.cameraSensitivity);
        _cameraSensitivityValue.SetValueWithoutNotify(_currentGameDataSettings.cameraSensitivity.ToString());

        _dataChanged = false;
        OnDataChange();
    }

    private void PopulateVFXField()
    {
        List<string> options = new List<string>();
        int id = -1;
        int idx = 0;
        foreach(VFXLevel level in Enum.GetValues(typeof(VFXLevel)))
        {
            options.Add(level.VFXToString());
            if(level == _currentGameDataSettings.vfxLevel) id = idx;
            idx++;
        }

        _vfxField.choices = options;
        _vfxField.index = id;
    }

    private void PopulateResolutionsFiled()
    {
        if(_resolutions == null) LoadResolutions();
        string resolution = $"{_currentGameDataSettings.resolutionWidth} x {_currentGameDataSettings.resolutionHeight}";
        int id = _resolutions.IndexOf(resolution);

        _resolutionField.choices = _resolutions;
        _resolutionField.index = id;
    }

    private void LoadResolutions()
    {
        var resolutions = Screen.resolutions;

        _resolutions = new List<string>();

        for(int i = resolutions.Length; i > 0; i--)
        {
            string option = $"{resolutions[i-1].width} x {resolutions[i-1].height}";
            _resolutions.Add(option);
        }
    }

    /// <summary>
    /// Animates the settings menu vertically between its visible and hidden positions.
    /// </summary>
    /// <returns>Coroutine that performs the transition over the configured duration.</returns>
    public IEnumerator AnimateTransition()
    {
        float start = _settingsMenuContainer.resolvedStyle.translate.y;
        float end = start == 0f? -_settingsMenuContainer.resolvedStyle.height: 0f;
        float elapsed = 0f;
        float t = 0f;

        yield return null;
        while(t < 1f)
        {
            elapsed += Time.deltaTime;
            t = Mathf.Clamp01(elapsed / _animDuration);

            _settingsMenuContainer.style.translate = new Translate(
            0,
            Mathf.Lerp(start, end, t),
            0);
            yield return null;
        }
    }
}