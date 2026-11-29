public struct LevelImprovements
{
    public bool timeImporved;
    public bool roomsGradeImproved;
    public bool difficultyGradeImproved;

    public LevelImprovements(bool timeImporved, bool roomsGradeImproved, bool difficultyGradeImproved)
    {
        this.timeImporved = timeImporved;
        this.roomsGradeImproved = roomsGradeImproved;
        this.difficultyGradeImproved = difficultyGradeImproved;
    }
}