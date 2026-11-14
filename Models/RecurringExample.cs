using ParaTrackDto.Types;

namespace ParaTrackDto.Models
{
    public class RecurringExample
    {
        public ScheduleType ScheduleType { get; set; }

        public required string PatternString { get; set; }

        public required string OriginalPatternString { get; set; }

        public DateTimeOffset[] NextThreeOccurrences { get; set; } = [];
    }
}
