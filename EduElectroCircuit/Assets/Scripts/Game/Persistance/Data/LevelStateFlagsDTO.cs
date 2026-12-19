/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: LevelStateFlagsDTO
 */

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