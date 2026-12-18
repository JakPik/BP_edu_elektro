using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class LevelEndDisplay
{
    private GameUIControl _gameUIControl;
    private VisualElement _levelEndPanel;

    private Label _levelName;

    private Image _star;

    private Label _timeValue;
    private Label _timeGrade;
    private Label _timeGradeImprove;
    private Label _roomsGrades;
    private Label _roomFinalGrade;
    private Label _roomGradeImprove;
    private Label _levelGrade;
    private Label _LevelGradeImprove;
    private Label _levelDifficulty;
    private Button _menu;
    private Button _nextLevel;

    public LevelEndDisplay(GameUIControl gameUIControl, VisualElement levelEndPanel)
    {
        _gameUIControl = gameUIControl;
        _levelEndPanel = levelEndPanel;

        _levelName = _levelEndPanel.Q<Label>("LevelName");
        _star = _levelEndPanel.Q<Image>("Star");
        _levelDifficulty = _levelEndPanel.Q<Label>("DifficultyLabel");
        _timeValue = _levelEndPanel.Q<Label>("TimeValue");
        _timeGrade = _levelEndPanel.Q<Label>("TimeGrade");
        _timeGradeImprove = _levelEndPanel.Q<Label>("TimeGradeImprove");
        _roomsGrades = _levelEndPanel.Q<Label>("RoomsGrades");
        _roomFinalGrade = _levelEndPanel.Q<Label>("RoomFinalGrade");
        _roomGradeImprove = _levelEndPanel.Q<Label>("RoomGradeImprove");
        _levelGrade = _levelEndPanel.Q<Label>("LevelGrade");
        _LevelGradeImprove = _levelEndPanel.Q<Label>("LevelGradeImprove");
        _menu = _levelEndPanel.Q<Button>("Menu");
        _nextLevel = _levelEndPanel.Q<Button>("NextLevel");
    }

    public void OnEnable()
    {
        _menu.clicked += _gameUIControl.OnMainMenu;
        _nextLevel.clicked += _gameUIControl.OnNextLevel;
        _menu.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
        _nextLevel.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
    }

    public void OnDisable()
    {
        _menu.clicked -= _gameUIControl.OnMainMenu;
        _nextLevel.clicked -= _gameUIControl.OnNextLevel;
    }

    public void OnLevelEnd(DifficultyData levelData, LevelImprovements levelImprovements)
    {
        _gameUIControl.LockControls();
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        _levelName.text = SceneManager.GetActiveScene().name.Replace("Level_", "Úroveň ");

        _levelDifficulty.text = PersistanceManager.GetLevelDifficultyDisplayValue();

        _timeValue.text = levelData.GetTimeToString();

        _timeGrade.text = EvaluationGradeExtensions.ToDisplayString(levelData.TimeGrade);

        _roomsGrades.text = levelData.GetRoomGradesToString();
        _roomFinalGrade.text = EvaluationGradeExtensions.ToDisplayString(levelData.RoomsGrade);

        _levelGrade.text = EvaluationGradeExtensions.ToDisplayString(levelData.DifficultyGrade);

        _gameUIControl.StartCoroutine(LevelCompletion());

        _gameUIControl.StartCoroutine(ShowLevelEndPanel(levelData.Star ,levelImprovements));
    }

    private IEnumerator LevelCompletion()
    {
        PersistanceManager.OnLevelCompletion();
        yield return null;
    }

    private IEnumerator ShowLevelEndPanel(bool fullComplete, LevelImprovements levelImprovements)
    {
        _gameUIControl.SwitchPanels(GUI_Transition.SHOW_LEVEL_END_PANEL);
        
        if(fullComplete)
        {
            yield return new WaitForSeconds(0.7f);
            _star.AddToClassList("star_visible");
        }
        
        if(levelImprovements.timeImporved)
        {
            yield return new WaitForSeconds(0.5f);
            _timeGradeImprove.RemoveFromClassList("update_tag_hidden");
        }
        
        if(levelImprovements.roomsGradeImproved)
        {
            yield return new WaitForSeconds(0.5f);
            _roomGradeImprove.RemoveFromClassList("update_tag_hidden");
        }
        
        if(levelImprovements.difficultyGradeImproved)
        {
            yield return new WaitForSeconds(0.5f);
            _LevelGradeImprove.RemoveFromClassList("update_tag_hidden");
        }

        
    }
}