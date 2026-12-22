/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: MainMenuUIControl
 */

using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

using System.Collections.Generic;

/// <summary>
/// Coordinates the main menu UI, settings, level selection and transitions
/// between menu screens and the main gameplay scene.
/// Initializes persistence data and applies settings during startup.
/// </summary>
public class MainMenuUIControl : MonoBehaviour
{
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private string mainGameSceneName = "DemoScene";

    [SerializeField] private LevelSelect _levelSelect;
    [SerializeField] private MainMenu _mainMenu;
    [SerializeField] private SettingsMenu _settingsMenu;

    private VisualElement _fadePanel; 

    /// <summary>
    /// Initializes persistence, retrieves the fade panel, creates initial
    /// level state data when necessary, and initializes the settings menu.
    /// Starts applying the current settings.
    /// </summary>
    private void Awake() {
        PersistanceManager.InitPersistance();
        _fadePanel = _uiDocument.rootVisualElement.Q<VisualElement>("FadeScreen");

        if(!JsonManager.GetDirectoryStateFlagsExists())
        {
            FirstGameLoad();
        }

        _settingsMenu.InitSettingsMenu(this, _uiDocument.rootVisualElement.Q<VisualElement>("SettingsPanel"), Transition, OnDataChange);

        StartCoroutine(UpdateData());
    }

    /// <summary>
    /// Initializes the level selection and main menu interfaces,
    /// then populates the available levels.
    /// </summary>
    private void Start() {
        _levelSelect.InitLevelSelect(_uiDocument.rootVisualElement.Q<VisualElement>("LevelSelectContainer"), Transition);
        _mainMenu.InitMainMenu(_uiDocument.rootVisualElement.Q<VisualElement>("MainMenuContainer"), Transition);
        _levelSelect.PopulateLevelSelect();
    }

    /// <summary>
    /// Starts applying updated settings through the fade transition.
    /// </summary>
    private void OnDataChange()
    {
        StartCoroutine(UpdateData());
    }

    /// <summary>
    /// Fades the screen out, applies the current settings, waits briefly,
    /// and fades the screen back in.
    /// </summary>
    /// <returns>Coroutine that applies settings with a screen fade.</returns>
    private IEnumerator UpdateData()
    {
        yield return StartCoroutine(Fade(true));
        _settingsMenu.UpdateData();
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Fade(false));
    }

    /// <summary>
    /// Creates initial level state flags for all levels when no saved
    /// level state data exists. The first level is initialized separately
    /// from the remaining levels.
    /// </summary>
    private void FirstGameLoad()
    {
        List<LevelStaticDTO> levelStaticDTOs = JsonManager.LoadLevelsStaticData();
        //bool first = true;
        foreach(LevelStaticDTO levelStaticDTO in levelStaticDTOs)
        {
            // All levels are unlocked by default for showcase purposes.
            if(true)
            {
                JsonManager.SaveLevelStateFlags(new LevelStateFlagsDTO(false), levelStaticDTO.loadSceneID);
                //first = false;
                continue;
            }
            //JsonManager.SaveLevelStateFlags(new LevelStateFlagsDTO(), levelStaticDTO.loadSceneID);
        }
    }

    /// <summary>
    /// Starts the coroutine responsible for executing the requested menu transition.
    /// </summary>
    /// <param name="transition">Transition to perform.</param>
    public void Transition(MenuTransitions transition)
    {
        StartCoroutine(AnimateTransition(transition));
    }

    /// <summary>
    /// Executes the requested transition between menu screens or into gameplay,
    /// including panel animations and transition audio.
    /// </summary>
    /// <param name="transition">Transition to perform.</param>
    /// <returns>Coroutine that performs the transition.</returns>
    private IEnumerator AnimateTransition(MenuTransitions transition)
    {
        switch(transition)
        {
            case MenuTransitions.TO_GAME:
                yield return StartCoroutine(LoadMainGameScene(PersistanceManager.GetLevelIDToLoad()));
                break;
            case MenuTransitions.MAIN_MENU_TO_CONTINUE_GAME:
                break;
            case MenuTransitions.MAIN_MENU_TO_LEVELS:
                UIAudioManager.Instance.PlaySlide(false);
                yield return StartCoroutine(_mainMenu.AnimateTransition());
                yield return new WaitForSeconds(0.1f);
                UIAudioManager.Instance.PlaySlide(true);
                yield return StartCoroutine(_levelSelect.AnimateTransition());
                break;
            case MenuTransitions.LEVELS_TO_MAIN_MENU:
                UIAudioManager.Instance.PlaySlide(false);
                yield return StartCoroutine(_levelSelect.AnimateTransition());
                yield return new WaitForSeconds(0.1f);
                UIAudioManager.Instance.PlaySlide(true);
                yield return StartCoroutine(_mainMenu.AnimateTransition());
                break;
            case MenuTransitions.SETTINGS_TO_MENU:
                UIAudioManager.Instance.PlaySlide(false);
                yield return StartCoroutine(_settingsMenu.AnimateTransition());
                yield return new WaitForSeconds(0.1f);
                UIAudioManager.Instance.PlaySlide(true);
                yield return StartCoroutine(_mainMenu.AnimateTransition());
            break;
            case MenuTransitions.MENU_TO_SETTINGS:
                UIAudioManager.Instance.PlaySlide(false);
                yield return StartCoroutine(_mainMenu.AnimateTransition());
                yield return new WaitForSeconds(0.1f);
                UIAudioManager.Instance.PlaySlide(true);
                yield return StartCoroutine(_settingsMenu.AnimateTransition());
            break;
            default:
                break;
        }
    }

    /// <summary>
    /// Fades the screen to black and loads the specified gameplay scene.
    /// </summary>
    /// <param name="scene">Name of the scene to load.</param>
    /// <returns>Coroutine that waits for the fade to complete before loading the scene.</returns>
    private IEnumerator LoadMainGameScene(string scene)
    {
        yield return StartCoroutine(Fade(true));
        while (_fadePanel.resolvedStyle.opacity != 1f)
        {
            yield return null;
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
    }

    /// <summary>
    /// Triggers the fade-in or fade-out animation by changing the fade panel's
    /// USS class and waits until the target opacity is reached.
    /// </summary>
    /// <param name="fadeIn">True to fade to black; false to reveal the screen.</param>
    /// <returns>Coroutine that waits for the fade animation to complete.</returns>
    private IEnumerator Fade(bool fadeIn = false)
    {
        StyleFloat target = fadeIn ? 1f : 0f;
        if(target == _fadePanel.resolvedStyle.opacity) yield break;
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
    }
}