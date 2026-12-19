/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LoggerSO
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// ScriptableObject responsible for formatting, filtering, and outputting log messages.
/// Supports colored Unity Console logs and writing logs to a Markdown file.
/// </summary>
[CreateAssetMenu(fileName = "Logger", menuName = "Utils/LoggerSO")]
public class LoggerSO : ScriptableObject
{
    [SerializeField] private Color info;
    [SerializeField] private Color success;
    [SerializeField] private Color warning;
    [SerializeField] private Color error;
    [SerializeField] private Color exception;
    [SerializeField] private Color @event;
    [SerializeField] private Color calculation;

    [SerializeField] private List<string> excludeLabels;
    [SerializeField] private List<LogType> excludeTypes;

    private static string filePath = null;

    /// <summary>
    /// Logs a categorized message with a label using the configured log color.
    /// Optionally writes the message to the log file.
    /// </summary>
    /// <param name="label">Label identifying the log entry.</param>
    /// <param name="msg">Message to log.</param>
    /// <param name="type">Category determining the log color and filtering rules.</param>
    public void Log(string label, string msg, LogType type)
    {
        if (filePath != null) WriteToLog($"<span style=\"color:#{GetColor(type)}\">[{type}] - {label}</span><span style=\"color:white\">: {msg}</span>");

        if (SkipLog(label, type)) return;
        Debug.Log($"<color=#{GetColor(type)}>[{type}] - {label}</color><color=white>: {msg}</color>");
    }

    /// <summary>
    /// Logs an event message using the configured event color.
    /// Optionally writes the message to the log file.
    /// </summary>
    /// <param name="msg">Description of the event.</param>
    public void LogEvent(string msg)
    {
        LogType type = LogType.EVENT;
        if (filePath != null) WriteToLog($"<span style=\"color:#{GetColor(type)}\">[{type}]</span><span style=\"color:white\">: {msg}</span>");

        if (SkipLog(null, type)) return;
        Debug.Log($"<color=#{GetColor(type)}>[{type}]</color><color=white>: {msg}</color>");
    }

    /// <summary>
    /// Logs a UI-related message together with a comparison condition and its origin.
    /// Uses the configured error color.
    /// </summary>
    /// <param name="msg">Message describing the UI interaction.</param>
    /// <param name="compare">Comparison condition to display in the log.</param>
    /// <param name="origin">String representation of the object or source associated with the message.</param>
    public void LogUI(string msg, string compare, string origin)
    {
        LogType type = LogType.ERROR;
        if (filePath != null) WriteToLog($"<span style=\"color:#{GetColor(type)}\">[{type}] - UI</span><span style=\"color:white\">: {msg}</span><span style=\"color:#{GetColor(type)}\">{compare}</span><span style=\"color:white\">:\n{origin}</span>");

        if (SkipLog(null, type)) return;
        Debug.Log($"<color=#{GetColor(type)}>[{type}] - UI</color><color=white>: {msg} </color><color=#{GetColor(type)}>{compare}</color><color=white>:\n{origin}</color>");
    }

    /// <summary>
    /// Logs a calculation together with its input and output values.
    /// Uses the configured calculation color.
    /// </summary>
    /// <param name="label">Label identifying the calculation.</param>
    /// <param name="msg">Description of the calculation.</param>
    /// <param name="input">Input values used in the calculation.</param>
    /// <param name="output">Result of the calculation.</param>
    public void LogCalculation(string label, string msg, string input, string output)
    {
        LogType type = LogType.CALCULATION;
        if (filePath != null) WriteToLog($"<span style=\"color:#{GetColor(type)}\">[{type}] - {label}</span><span style=\"color:white\">: {msg}\n{input}\n{output}</span>");

        if (SkipLog(null, type)) return;
        Debug.Log($"<color=#{GetColor(type)}>[{type}] - {label}</color><color=white>: {msg}\n{input}\n{output}</color>");
    }

    private string GetColor(LogType type)
    {
        return type switch
        {
            LogType.INFO => info.ToHexString(),
            LogType.SUCCESS => success.ToHexString(),
            LogType.WARNING => warning.ToHexString(),
            LogType.ERROR => error.ToHexString(),
            LogType.EXCEPTION => exception.ToHexString(),
            LogType.EVENT => @event.ToHexString(),
            LogType.CALCULATION => calculation.ToHexString(),
            _ => "white"
        };
    }

    private bool SkipLog(string label, LogType type)
    {
        if (type == LogType.ERROR || type == LogType.EXCEPTION) return false;
        if (excludeTypes.Contains(type)) return true;
        if (label != null && excludeLabels.Any<string>(item => label.ToUpper().Contains(item))) return true;
        return false;
    }

    /// <summary>
    /// Initializes file logging by creating or overwriting the log file
    /// in the application's persistent data directory.
    /// </summary>
    public static void StartLogging()
    {
        filePath = Path.Combine(Application.persistentDataPath, "log.md");

        File.WriteAllText(filePath, "# Game Log\n");
    }

    private static void WriteToLog(string log)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");
        string line = "\n- **[" + time + "]** - " + log;
        File.AppendAllText(filePath, line);
    }

    public static LoggerSO LoadOrCreate() => Resources.Load<LoggerSO>("ScriptableObjects/Utils/LoggerSO");
}