/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Logger
 */

using System.Diagnostics;

/// <summary>
/// Provides static methods for logging application messages, calculations,
/// node activity, UI interactions, and events in the Unity Editor.
/// </summary>
public static class Logger
{
    private static LoggerSO _instance;
    private static LoggerSO Instance
    {
        get
        {
            if (_instance == null)
                _instance = LoggerSO.LoadOrCreate();
            return _instance;
        }
    }

    /// <summary>
    /// Logs a message together with the string representation of the specified object.
    /// </summary>
    /// <param name="obj">Object whose information should be included in the log.</param>
    /// <param name="label">Label identifying the log entry.</param>
    /// <param name="msg">Message to log.</param>
    /// <param name="type">Category of the log message.</param>
    [Conditional("UNITY_EDITOR")]
    public static void Log<T>(T obj, string label, string msg, LogType type)
    {
        Instance.Log(label, msg + "\n" + obj.ToString(), type);
    }

    /// <summary>
    /// Logs a calculation together with its input and output values.
    /// </summary>
    /// <param name="label">Label identifying the calculation.</param>
    /// <param name="msg">Description of the calculation.</param>
    /// <param name="input">Input values used in the calculation.</param>
    /// <param name="output">Result of the calculation.</param>
    [Conditional("UNITY_EDITOR")]
    public static void LogCalculation(string label, string msg, string input, string output)
    {
        Instance.LogCalculation(label, msg, input, output);
    }

    /// <summary>
    /// Logs a message associated with a node, including the node's string representation.
    /// </summary>
    /// <param name="obj">Node object whose information should be included in the log.</param>
    /// <param name="msg">Message to log.</param>
    /// <param name="type">Category of the log message.</param>
    [Conditional("UNITY_EDITOR")]
    public static void LogNode<T>(T obj, string msg, LogType type)
    {
        Instance.Log("NODE", msg + "\n" + obj.ToString(), type);
    }

    /// <summary>
    /// Logs a UI-related message together with an object's string representation
    /// and a comparison value.
    /// </summary>
    /// <param name="obj">Object whose information should be included in the log.</param>
    /// <param name="msg">Message to log.</param>
    /// <param name="compare">Comparison condition to display in the log.</param>
    [Conditional("UNITY_EDITOR")]
    public static void LogUI<T>(T obj, string msg, string compare)
    {
        Instance.LogUI(msg, compare, obj.ToString());
    }

    /// <summary>
    /// Logs a UI-related message together with the object's string representation.
    /// </summary>
    /// <param name="obj">Object whose information should be included in the log.</param>
    /// <param name="msg">Message to log.</param>
    /// <param name="type">Category of the log message.</param>
    [Conditional("UNITY_EDITOR")]
    public static void LogUI<T>(T obj, string msg, LogType type)
    {
        Instance.Log("UI", msg + "\n" + obj.ToString(), type);
    }

    /// <summary>
    /// Logs an event message together with the string representation of the specified object.
    /// </summary>
    /// <param name="obj">Object whose information should be included in the log.</param>
    /// <param name="msg">Message to log.</param>
    [Conditional("UNITY_EDITOR")]
    public static void LogEvent<T>(T obj, string msg)
    {
        Instance.LogEvent(msg + "\n" + obj.ToString());
    }
}
