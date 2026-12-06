/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: RoomCommandEvent
 */

public class VFXLevelChange : EventBaseType
{
    public VFXLevel vFXLevel;

    public VFXLevelChange(VFXLevel vFXLevel)
    {
        this.vFXLevel = vFXLevel;
    }

    public override string DisplayData()
    {
        return "(VFX level set to:" + vFXLevel.ToString() + ")";
    }
}