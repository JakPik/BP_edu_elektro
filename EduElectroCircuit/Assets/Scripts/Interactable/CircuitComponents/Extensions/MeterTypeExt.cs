/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: MeterTypeExt
 */

/// <summary>
/// Provides extension methods for working with meter types.
/// </summary>
public static class MeterTypeExt
{
    /// <summary>
    /// Converts a meter type into its corresponding display string.
    /// </summary>
    /// <param name="meterType">Meter type to convert.</param>
    /// <returns>The display string associated with the specified meter type, or an empty string if the type is not recognized.</returns>
    public static string MeterTypeToString(this MeterType meterType)
    {
        return meterType switch
        {
            MeterType.OHMMETER => "Ohmmeter",
            MeterType.VOLTMETER => "Voltmeter",
            MeterType.AMPMETER => "Ampermeter",
            _ => ""
        };
    }
}