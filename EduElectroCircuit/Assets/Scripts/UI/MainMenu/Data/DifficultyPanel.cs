/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: DifficultyPanel
 */

using UnityEngine.UIElements;

/// <summary>
/// Holds references to the UI elements displaying a difficulty's
/// completion results, including its star, grades, time, and room results.
/// </summary>
public struct DifficultyPanel
{
    /// <summary>
    /// The root visual element of the difficulty panel.
    /// </summary>
    public VisualElement _panel;

    /// <summary>
    /// The image displaying the completion star.
    /// </summary>
    public Image _star;

    /// <summary>
    /// The label displaying the overall difficulty grade.
    /// </summary>
    public Label _difficultyGrade;

    /// <summary>
    /// The label displaying the completion time.
    /// </summary>
    public Label _time;

    /// <summary>
    /// The label displaying the grade achieved for completion time.
    /// </summary>
    public Label _timeGrade;

    /// <summary>
    /// The label displaying the individual room grades.
    /// </summary>
    public Label _roomGrades;

    /// <summary>
    /// The label displaying the overall room grade.
    /// </summary>
    public Label _roomsGrade;
}