/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelEndDisplay
 */

using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Manages the level completion screen, displaying the player's results,
/// earned star, grades, improvements, and navigation options.
/// </summary>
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

    /// <summary>
    /// Initializes the level completion display and retrieves its UI elements
    /// from the supplied visual tree.
    /// </summary>
    /// <param name="gameUIControl">The UI controller used for navigation, transitions, and coroutines.</param>
    /// <param name="levelEndPanel">The root visual element of the level completion panel.</param>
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
        _menu.clicked += _gameUIControl.OnMainMenuPressed;
        _nextLevel.clicked += _gameUIControl.OnNextLevel;
        _menu.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
        _nextLevel.RegisterCallback<PointerEnterEvent>(evt => UIAudioManager.Instance?.PlayButtonHover());
    }

    public void OnDisable()
    {
        _menu.clicked -= _gameUIControl.OnMainMenuPressed;
        _nextLevel.clicked -= _gameUIControl.OnNextLevel;
    }

    /// <summary>
    /// Prepares and displays the level completion results, including the
    /// level name, difficulty, completion time, and grades.
    /// Also unlocks player controls and starts the completion and display sequences.
    /// </summary>
    /// <param name="levelData">The player's results and grades for the completed level.</param>
    /// <param name="levelImprovements">Information about improvements compared to previous results.</param>
    public void OnLevelEnd(DifficultyData levelData, LevelImprovements levelImprovements)
    {
        _gameUIControl.LockControls();
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        _levelName.text = SceneManager.GetActiveScene().name.Replace("Level_", "Úroveň ");

        _levelDifficulty.text = PersistanceManager.GetLevelDifficulty().ToDisplayString();

        _timeValue.text = levelData.GetTimeToString();

        _timeGrade.text = levelData.TimeGrade.ToDisplayString();

        _roomsGrades.text = levelData.GetRoomGradesToString();
        _roomFinalGrade.text = levelData.RoomsGrade.ToDisplayString();

        _levelGrade.text = levelData.DifficultyGrade.ToDisplayString();

        _gameUIControl.StartCoroutine(LevelCompletion());

        _gameUIControl.StartCoroutine(ShowLevelEndPanel(levelData.Star ,levelImprovements));
    }

    /// <summary>
    /// Processes level completion and updates the persistent completion data.
    /// </summary>
    private IEnumerator LevelCompletion()
    {
        PersistanceManager.OnLevelCompletion();
        yield return null;
    }

    /// <summary>
/// Plays the level completion panel transition and sequentially reveals
/// the earned star and indicators for improved grades.
/// </summary>
/// <param name="fullComplete">Whether the player achieved full level completion for the current difficulty.</param>
/// <param name="levelImprovements">Information about which grades have improved.</param>
    private IEnumerator ShowLevelEndPanel(bool fullComplete, LevelImprovements levelImprovements)
    {
        _gameUIControl.Transition(MenuTransitions.SHOW_LEVEL_END_PANEL);
        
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