using ParaTrackDto.Types;

namespace ParaTrackDto.Models
{
    public class RecPatternDto
    {
        public Guid RecPatternId { get; set; }

        public ScheduleType? PatternType { get; set; }

        // e.g., every 2 weeks / every 3 months
        public int? Interval { get; set; }

        // Bitmask for day filtering (Sunday..Saturday)
        public ScheduleDayFlags? DayFlags { get; set; }

        // Additional day-set selectors
        public bool? IncludeWeekdays { get; set; }
        public bool? IncludeWeekends { get; set; }
        public bool? IncludeHolidays { get; set; }

        // Intraday behavior (specific times list vs every N hours)
        public ScheduleTimePatternMode? TimePatternMode { get; set; }

        // Used when TimePatternMode = EveryNHours
        public int? HourInterval { get; set; }
        public int? MinuteOfHour { get; set; }

        // Optional time window for interval execution (supports overnight windows)
        public TimeSpan? WindowStartTime { get; set; }
        public TimeSpan? WindowEndTime { get; set; }
        public bool? IsOvernightWindow { get; set; }

        // Monthly pattern mode
        public ScheduleMonthlyPatternMode? MonthlyPatternMode { get; set; }

        // DayOfMonth monthly rule (e.g., day 10)
        public int? DayOfMonth { get; set; }

        public string? DaysOfMonth { get; set; }

        // Nth-weekday monthly rule (e.g., first Monday)
        public ScheduleOrdinal? MonthlyOrdinal { get; set; }
        public DayOfWeek? MonthlyDayOfWeek { get; set; }

        // Minimum days apart monthly rule (e.g., once a month at least 14 days apart)
        public int? MinimumDaysApart { get; set; }

        // Optional yearly selector (for yearly cadence)
        public int? MonthOfYear { get; set; }

        // Yearly pattern mode
        public ScheduleYearlyPatternMode? YearlyPatternMode { get; set; }

        // Nth-weekday yearly rule (e.g., second Wednesday of June)
        public ScheduleOrdinal? YearlyOrdinal { get; set; }
        public DayOfWeek? YearlyDayOfWeek { get; set; }

        public string? PatternString { get; set; }

        public virtual ICollection<RecPatternTimeDto>? TimesOfDay { get; set; } = null;
    }
}
