/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LabelStylesExt
 */

/// <summary>
/// Provides extension methods for converting label styles into UI Toolkit USS class names.
/// </summary>
public static class LabelStylesExt
{
    /// <summary>
    /// Returns the USS class name associated with the specified label style.
    /// </summary>
    /// <param name="labelStyle">The label style to convert.</param>
    /// <returns>The corresponding USS class name.</returns>
    public static string ToClassString(this LabelStyles labelStyle)
    {
        switch (labelStyle)
        {
            case LabelStyles.ERROR:
                return "text-error";
            case LabelStyles.SUCCESS:
                return "text-success";
            case LabelStyles.PARAMETER:
                return "text-parameter";
            case LabelStyles.INFO:
            default:
                return "text-info";
        }
    }
}