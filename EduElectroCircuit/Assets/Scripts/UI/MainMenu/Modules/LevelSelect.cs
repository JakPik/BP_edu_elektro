/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelSelect
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Manages the level selection interface, including level availability,
/// difficulty selection, completion records, and navigation to gameplay.
/// </summary>
[Serializable]
public class LevelSelect
{
    [SerializeField] private VisualTreeAsset levelSelectTab;
    [SerializeField] private Texture _lockUnlocked;
    [SerializeField] private Texture _lockLocked;
    [SerializeField] private Texture2D _levelFrameNormal;
    [SerializeField] private Texture2D _levelFrameGold;
    [SerializeField] private Texture2D _levelGradeNormal;
    [SerializeField] private Texture2D _levelGradeGold;

    [SerializeField] private float _animDuration = 0.8f;

    private Label _levelName;
    private Label _levelGrade;
    private DifficultyPanel _easyPanel;
    private DifficultyPanel _normalPanel;
    private DifficultyPanel _hardPanel;
    private ScrollView _scrollView;
    private Dictionary<int, LevelData> _levelData;
    private Button _selectedButton;
    private Button _levelStart;
    private Button _back;

    private DropdownField _difficultyField;

    private VisualElement _levelSelectContainer;
    private VisualElement _levelSelectPanel;
    private VisualElement _levelDetailFrame;

    private Image _levelImage;
    private Action<MenuTransitions> _transitonAction;
    private LevelData _selectedLevel;

    private List<string> _difficultyChoices;

    /// <summary>
    /// Initializes the level selection interface, retrieves its UI elements,
    /// loads static level data, and configures the available difficulty options
    /// and UI callbacks.
    /// </summary>
    /// <param name="levelSelectContainer">The root visual element containing the level selection UI.</param>
    /// <param name="transitionAction">Callback used to request transitions to other menus or gameplay.</param>
    public void InitLevelSelect(VisualElement levelSelectContainer, Action<MenuTransitions> transitionAction)
    {
        _transitonAction = transitionAction;
        _levelSelectContainer = levelSelectContainer;
        _levelSelectPanel = _levelSelectContainer.Q<VisualElement>("LevelSelectPanel");
        _levelSelectPanel.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);

        _levelDetailFrame = _levelSelectContainer.Q<VisualElement>("LevelDetailFrame");

        _levelName = _levelSelectContainer.Q<Label>("LevelName");
        _levelGrade = _levelSelectContainer.Q<Label>("LevelGrade");

        _easyPanel = DifficultyPanelLoader(_levelSelectContainer.Q<VisualElement>("EasyPanel"));
        _normalPanel = DifficultyPanelLoader(_levelSelectContainer.Q<VisualElement>("NormalPanel"));
        _hardPanel = DifficultyPanelLoader(_levelSelectContainer.Q<VisualElement>("HardPanel"));

        _levelImage = _levelSelectContainer.Q<Image>("LevelImage");

        _scrollView = _levelSelectContainer.Q<ScrollView>("ScrollView");

        _difficultyField = _levelSelectContainer.Q<DropdownField>("DifficultyField");

        _difficultyField.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());
        _difficultyField.RegisterCallback<PointerDownEvent>(evt => UIAudioManager.Instance.PlayButtonClick());

        _levelStart =_levelSelectContainer.Q<Button>("LevelStart");
        _back =_levelSelectContainer.Q<Button>("Back");
        _levelStart.clicked += OnLevelStart;
        _back.clicked += OnMenuBack;

        
        _levelStart.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());
        _back.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());

        _levelData = new Dictionary<int, LevelData>();

        List<LevelStaticDTO> levelStaticDTOs = JsonManager.LoadLevelsStaticData();
        foreach(LevelStaticDTO levelStaticDTO in levelStaticDTOs)
        {
            if(int.TryParse(levelStaticDTO.loadSceneID.Split("_")[1], out int idx))
            {
                _levelData.Add(idx ,new LevelData(levelStaticDTO.DTO_ToLevelStaticData()));
            }
            else
            {
                throw new Exception("level Name: " + levelStaticDTO.loadSceneID + " does not contain parseable Index");
            }
        }
        _difficultyChoices = new List<string>();

        foreach(LevelDifficulty levelDifficulty in Enum.GetValues(typeof(LevelDifficulty))) {
            if(levelDifficulty == LevelDifficulty.HARD) continue;
            _difficultyChoices.Add(levelDifficulty.ToDisplayString());
        }
        _difficultyField.choices = _difficultyChoices;
        _difficultyField.index = 0;

        _difficultyField.RegisterValueChangedCallback(evt => {
            try
            {
                LevelDifficultyExtension.ToLevelDifficulty(evt.newValue);
            }
            catch
            {
                Logger.Log(this, "Level Difficulty Parsing", "Value \"" + evt.newValue +"\" is not a defined key in => LevelDifficulty enum", LogType.ERROR);
                throw new Exception("Could not Parse Level Difficulty");
            }
        });
    }

    private void OnGeometryChanged(GeometryChangedEvent evt)
    {
        _levelSelectContainer.style.translate = new Translate(0,
            -_levelSelectContainer.resolvedStyle.height, 0);
    }

    /// <summary>
    /// Animates the level selection container between its visible and hidden positions.
    /// </summary>
    /// <returns>An enumerator that runs the transition animation.</returns>
    public IEnumerator AnimateTransition()
    {
        float start = _levelSelectContainer.resolvedStyle.translate.y;
        float end = start == 0f? -_levelSelectContainer.resolvedStyle.height: 0f;
        float elapsed = 0f;
        float t = 0f;

        yield return null;
        while(t < 1f)
        {
            elapsed += Time.deltaTime;
            t = Mathf.Clamp01(elapsed / _animDuration);

            _levelSelectContainer.style.translate = new Translate(
            0,
            Mathf.Lerp(start, end, t),
            0);
            yield return null;
        }
    }

    /// <summary>
    /// Returns to the main menu and plays the navigation button sound.
    /// </summary>
    private void OnMenuBack()
    {
        UIAudioManager.Instance.PlayButtonClick();
        _transitonAction.Invoke(MenuTransitions.LEVELS_TO_MAIN_MENU);
    }

    /// <summary>
    /// Starts the selected level using the currently selected difficulty
    /// and requests a transition into gameplay.
    /// </summary>
    private void OnLevelStart()
    {
        UIAudioManager.Instance.PlayButtonClick();
        PersistanceManager.SetLevelToLoad(_selectedLevel, LevelDifficultyExtension.ToLevelDifficulty(_difficultyField.value));
        _transitonAction.Invoke(MenuTransitions.TO_GAME);
    }

    /// <summary>
    /// Retrieves the UI elements belonging to a difficulty result panel
    /// and stores their references in a <see cref="DifficultyPanel"/> structure.
    /// </summary>
    /// <param name="panel">The visual element representing the difficulty panel.</param>
    /// <returns>A structure containing references to the panel's UI elements.</returns>
    private DifficultyPanel DifficultyPanelLoader(VisualElement panel)
    {
        DifficultyPanel difficultyPanel = new DifficultyPanel
        {
            _panel = panel,

            _star = panel.Q<Image>("Star"),

            _difficultyGrade = panel.Q<Label>("DifficultyGrade"),

            _time = panel.Q<Label>("Time"),
            _timeGrade = panel.Q<Label>("TimeGrade"),

            _roomGrades = panel.Q<Label>("RoomsGrades"),
            _roomsGrade = panel.Q<Label>("RoomFinalGrade")
        };
        return difficultyPanel;
    }

    /// <summary>
    /// Creates the level selection buttons from the loaded level data,
    /// applies their lock and completion styles, and selects the first level
    /// when it is available.
    /// </summary>
    public void PopulateLevelSelect()
    {
        for(int i = 1; i <= _levelData.Count; i++)
        {
            var item = levelSelectTab.Instantiate();

            var lv_num = item.Q<Label>("LV_Number");
            var lv_name = item.Q<Label>("LevelName");
            var lv_lock = item.Q<Image>("Lock");
            var button = item.Q<Button>("Button");

            int index = i;
            lv_num.text = "Lv." + index.ToString();
            lv_name.text = _levelData[i].LevelStaticData.LevelName;
            lv_lock.image = _levelData[i].LevelStaticData.LevelStateFlags.locked? _lockLocked: _lockUnlocked;

            button.RemoveFromClassList("levelTabButton_silver");

            if(_levelData[i].LevelStaticData.LevelStateFlags.locked)
            {
                button.AddToClassList("levelTabButton_locked");
            }
            else
            {
                button.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance.PlayButtonHover());
                if(_levelData[i].LevelStaticData.LevelStateFlags.fullComplete)
                {
                    button.AddToClassList("levelTabButton_gold");
                }
                else
                {
                    button.AddToClassList("levelTabButton_silver");
                }
                if(i == 1)
                {
                    button.AddToClassList("selected");
                    _selectedButton = button;
                    LoadLevelDetail(_levelData[i]);
                }
            }

            button.clicked += () =>
            {
                UIAudioManager.Instance.PlayButtonClick();
                OnLevelTabClicked(index, button);
            };

            _scrollView.Add(item);
        }
    }

    /// <summary>
    /// Handles level tab selection, ignoring locked levels and the currently
    /// selected level. Updates the selected tab and loads the chosen level's details.
    /// </summary>
    /// <param name="index">The index of the selected level.</param>
    /// <param name="button">The button representing the selected level.</param>
    private void OnLevelTabClicked(int index, Button button)
    {
        if(_levelData[index].LevelStaticData.LevelStateFlags.locked || button == _selectedButton) return;
        button.AddToClassList("selected");
        _selectedButton.RemoveFromClassList("selected");
        _selectedButton = button;
        
        LoadLevelDetail(_levelData[index]);
    }

    /// <summary>
    /// Loads and displays the selected level's information, including its name,
    /// overall grade, completion frame, difficulty records, and preview image.
    /// Loads persistent result data if it has not already been loaded.
    /// </summary>
    /// <param name="levelData">The level whose details should be displayed.</param>
    private void LoadLevelDetail(LevelData levelData)
    {
        if(levelData.LevelDynamicData == null)
        {
            levelData.LevelDynamicData = JsonManager.LoadLevelPersistenceData(levelData.LevelStaticData.LoadSceneID).DTO_ToLevelDynamicData();
        }
        _selectedLevel = levelData;
        _levelName.text = levelData.LevelStaticData.LevelName;
        _difficultyField.value = LevelDifficulty.EASY.ToDisplayString();

        _levelDetailFrame.style.backgroundImage = levelData.LevelStaticData.LevelStateFlags.fullComplete? _levelFrameGold : _levelFrameNormal;

        _levelGrade.text = levelData.LevelDynamicData.LevelGrade.ToDisplayString();
        _levelGrade.style.backgroundImage = levelData.LevelStaticData.LevelStateFlags.fullComplete? _levelGradeGold : _levelGradeNormal;
        LoadDifficultyDetail(_easyPanel, levelData.LevelDynamicData.BestEasyDifficultyScrore);
        LoadDifficultyDetail(_normalPanel, levelData.LevelDynamicData.BestNormalDifficultyScore);
        LoadDifficultyDetail(_hardPanel, levelData.LevelDynamicData.BestHardDifficultyScore);

        _levelImage.image = levelData.LevelStaticData.Image;
    }

    /// <summary>
    /// Updates a difficulty panel with the player's best recorded results,
    /// including completion star, grades, time, and individual room results.
    /// </summary>
    /// <param name="difficultyPanel">The panel whose contents should be updated.</param>
    /// <param name="levelData">The recorded results for the corresponding difficulty.</param>
    private void LoadDifficultyDetail(DifficultyPanel difficultyPanel, DifficultyData levelData)
    {
        difficultyPanel._star.style.display = levelData.Star? DisplayStyle.Flex: DisplayStyle.None;
        difficultyPanel._difficultyGrade.text = levelData.DifficultyGrade.ToDisplayString();

        difficultyPanel._time.text = levelData.GetTimeToString();
        difficultyPanel._timeGrade.text = levelData.TimeGrade.ToDisplayString();

        difficultyPanel._roomGrades.text = levelData.GetRoomGradesToString();
        difficultyPanel._roomsGrade.text = levelData.RoomsGrade.ToDisplayString();
    }
}