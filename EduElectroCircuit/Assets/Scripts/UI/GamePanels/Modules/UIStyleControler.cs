/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: UIStyleControler
 */

using System.Linq;
using UnityEngine.UIElements;

/// <summary>
/// Provides utility methods for managing UI Toolkit element styles.
/// </summary>
public static class UIStyleControler {

    /// <summary>
    /// Applies the specified label style by replacing existing USS classes,
    /// while preserving the base text class.
    /// </summary>
    /// <param name="label">The label to style.</param>
    /// <param name="labelStyle">The style to apply.</param>
    public static void StyleLabel(Label label, LabelStyles labelStyle)
    {
        string[] classes = label.GetClasses().ToArray();
        foreach (string className in classes)
        {
            if (className != "text-base")
                label.RemoveFromClassList(className);
        }
        label.AddToClassList(labelStyle.ToClassString());
    }
}