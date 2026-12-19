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

public class MainMenuUIControl : MonoBehaviour
{
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private string mainGameSceneName = "DemoScene";

    [SerializeField] private LevelSelect _levelSelect;
    [SerializeField] private MainMenu _mainMenu;
    [SerializeField] private SettingsMenu _settingsMenu;

    private VisualElement _fadePanel; 
    private void Awake() {
        PersistanceManager.InitPersistance();
        _fadePanel = _uiDocument.rootVisualElement.Q<VisualElement>("FadeScreen");

        if(!JsonManager.GetDirectoryStateFlagsExists())
        {
            FirstGameLoad();
        }

        _levelSelect.InitLevelSelect(_uiDocument.rootVisualElement.Q<VisualElement>("LevelSelectContainer"), Transition);
        _mainMenu.InitMainMenu(_uiDocument.rootVisualElement.Q<VisualElement>("MainMenuContainer"), Transition);
       // TemplateContainer template = _uiDocument.rootVisualElement.Q<TemplateContainer>("SettingsMenu");
        _settingsMenu.InitSettingsMenu(this, _uiDocument.rootVisualElement.Q<VisualElement>("SettingsPanel"), Transition, OnDataChange);

        

        _levelSelect.PopulateLevelSelect();

        StartCoroutine(UpdateData());
    }

    public void PlaySound(string key)
    {
        
    }

    private void OnDataChange()
    {
        StartCoroutine(UpdateData());
    }

    private IEnumerator UpdateData()
    {
        yield return StartCoroutine(FadeOut(true));
        _settingsMenu.UpdateData();
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(FadeOut(false));
    }

    private void FirstGameLoad()
    {
        List<LevelStaticDTO> levelStaticDTOs = JsonManager.LoadLevelsStaticData();
        bool first = true;
        foreach(LevelStaticDTO levelStaticDTO in levelStaticDTOs)
        {
            if(first)
            {
                JsonManager.SaveLevelStateFlags(new LevelStateFlagsDTO(false), levelStaticDTO.loadSceneID);
                first = false;
                continue;
            }
            JsonManager.SaveLevelStateFlags(new LevelStateFlagsDTO(), levelStaticDTO.loadSceneID);
        }
    }

    public void Transition(MenuTransitions transition)
    {
        StartCoroutine(AnimateTransition(transition));
    }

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

    private IEnumerator LoadMainGameScene(string scene)
    {
        yield return StartCoroutine(FadeOut(true));
        while (_fadePanel.resolvedStyle.opacity != 1f)
        {
            yield return null;
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
    }

    private IEnumerator FadeOut(bool fadeIn = false)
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