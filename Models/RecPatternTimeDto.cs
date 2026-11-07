namespace ParaTrackDto.Models
{
    public class RecPatternTimeDto
    {
        public Guid PatternTimeId { get; set; }

        public Guid? RecPatternId { get; set; }

        public TimeSpan? TimeOfDay { get; set; }

        public virtual RecPatternDto? Pattern { get; set; } = null;
    }
}
