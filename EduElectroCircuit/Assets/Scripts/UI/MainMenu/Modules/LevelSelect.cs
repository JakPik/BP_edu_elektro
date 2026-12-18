using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[System.Serializable]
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
        //_levelData = Resources.LoadAll<LevelSO>("ScriptableObjects/Levels");

        _difficultyField.RegisterValueChangedCallback(evt => {
            if(!Enum.TryParse(evt.newValue, out LevelDifficulty _))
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

    private void OnMenuBack()
    {
        UIAudioManager.Instance.PlayButtonClick();
        _transitonAction.Invoke(MenuTransitions.LEVELS_TO_MAIN_MENU);
    }

    private void OnLevelStart()
    {
        UIAudioManager.Instance.PlayButtonClick();
        PersistanceManager.SetLevelToLoad(_selectedLevel, Enum.Parse<LevelDifficulty>(_difficultyField.value));
        _transitonAction.Invoke(MenuTransitions.TO_GAME);
    }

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

    private void OnLevelTabClicked(int index, Button button)
    {
        if(_levelData[index].LevelStaticData.LevelStateFlags.locked || button == _selectedButton) return;
        button.AddToClassList("selected");
        _selectedButton.RemoveFromClassList("selected");
        _selectedButton = button;
        
        LoadLevelDetail(_levelData[index]);
    }

    private void LoadLevelDetail(LevelData levelData)
    {
        if(levelData.LevelDynamicData == null)
        {
            levelData.LevelDynamicData = JsonManager.LoadLevelPersistenceData(levelData.LevelStaticData.LoadSceneID).DTO_ToLevelDynamicData();
        }
        _selectedLevel = levelData;
        _levelName.text = levelData.LevelStaticData.LevelName;
        _difficultyField.value = LevelDifficulty.EASY.ToString();

        _levelDetailFrame.style.backgroundImage = levelData.LevelStaticData.LevelStateFlags.fullComplete? _levelFrameGold : _levelFrameNormal;

        _levelGrade.text = EvaluationGradeExtensions.ToDisplayString(levelData.LevelDynamicData.LevelGrade);
        _levelGrade.style.backgroundImage = levelData.LevelStaticData.LevelStateFlags.fullComplete? _levelGradeGold : _levelGradeNormal;
        LoadDifficultyDetail(_easyPanel, levelData.LevelDynamicData.BestEasyDifficultyScrore);
        LoadDifficultyDetail(_normalPanel, levelData.LevelDynamicData.BestNormalDifficultyScore);
        LoadDifficultyDetail(_hardPanel, levelData.LevelDynamicData.BestHardDifficultyScore);

        _levelImage.image = levelData.LevelStaticData.Image;

       // Texture2D texture2D = Resources.Load<Textture2D>("Textures/Level_1_thumbnail")
    }

    private void LoadDifficultyDetail(DifficultyPanel difficultyPanel, DifficultyData levelData)
    {
        difficultyPanel._star.style.display = levelData.Star? DisplayStyle.Flex: DisplayStyle.None;
        difficultyPanel._difficultyGrade.text = EvaluationGradeExtensions.ToDisplayString(levelData.DifficultyGrade);

        difficultyPanel._time.text = levelData.GetTimeToString();
        difficultyPanel._timeGrade.text = EvaluationGradeExtensions.ToDisplayString(levelData.TimeGrade);

        difficultyPanel._roomGrades.text = levelData.GetRoomGradesToString();
        difficultyPanel._roomsGrade.text = EvaluationGradeExtensions.ToDisplayString(levelData.RoomsGrade);
    }
}