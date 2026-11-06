namespace ParaTrackDto.Models
{
    public class RecurringPatternConvertModelDto
    {
        public required string RecurringPatternString { get; set; }

        public required RecurrencePatternDto RecurrencePattern { get; set; }
    }
}
