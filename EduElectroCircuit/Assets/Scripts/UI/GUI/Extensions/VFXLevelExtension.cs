public static class VFXLevelExtension
{
    public static string VFXToString(VFXLevel level)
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