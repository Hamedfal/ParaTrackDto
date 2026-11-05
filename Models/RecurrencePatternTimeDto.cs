namespace ParaTrackDto.Models
{
    public class RecurrencePatternTimeDto
    {
        public Guid PatternTimeId { get; set; }

        public Guid? PatternId { get; set; }

        public TimeSpan? TimeOfDay { get; set; }

        public virtual RecurrencePatternDto? Pattern { get; set; } = null;
    }
}
