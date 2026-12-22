/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: VFXLevelExt
 */

/// <summary>
/// Provides conversion methods between <see cref="VFXLevel"/> values
/// and their localized Czech string representations.
/// </summary>
public static class VFXLevelExt
{
    /// <summary>
    /// Converts a visual effects quality level into its Czech display label.
    /// </summary>
    /// <param name="level">The visual effects quality level to convert.</param>
    /// <returns>"Nízká" for low quality; otherwise, "Vysoká".</returns>
    public static string VFXToString(this VFXLevel level)
    {
        switch(level)
        {
            case VFXLevel.LOW_VFX:
                return "Nízká";
            default:
            case VFXLevel.HIGH_VFX:
                return "Vysoká";
        }
    }

    /// <summary>
    /// Parses a Czech display label into its corresponding visual effects quality level.
    /// Unknown or unrecognized values default to high quality.
    /// </summary>
    /// <param name="value">The localized quality label to parse.</param>
    /// <returns>The corresponding <see cref="VFXLevel"/> value.</returns>
    public static VFXLevel ParseToVFXLevel(string value)
    {
        switch(value)
        {
            case "Nízká":
                return VFXLevel.LOW_VFX;
            default:
            case "Vysoká":
                return VFXLevel.HIGH_VFX;
        }
    }
}