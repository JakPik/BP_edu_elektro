public class LevelStateFlagsDTO
{
    public bool locked;
    public bool fullComplete;

    public LevelStateFlagsDTO(bool locked = true)
    {
        this.locked = locked;
        fullComplete = false;
    }
}